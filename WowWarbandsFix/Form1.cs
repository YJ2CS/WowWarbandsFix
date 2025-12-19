using System.Text.Json;
using WowWarbandsFix.Base;
using WowWarbandsFix.Common;

namespace WowWarbandsFix
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ReadConfig();
        }

        private void ReadConfig()
        {
            // 从 运行目录下面的 appsettings.json 中读取配装
            try
            {
                var readAllText = File.ReadAllText("appsettings.json");
                var config = JsonSerializer.Deserialize<AppConfig>(readAllText);
                if (config != null)
                {
                    txtFilePath.Text = config.FilePath;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message + e.StackTrace);
            }
        }

        private void WriteConfig()
        {
            var config = new AppConfig
            {
                FilePath = txtFilePath.Text
            };
            var json = JsonSerializer.Serialize(config);
            File.WriteAllText("appsettings.json", json);
        }

        private string _selectedFilePath = string.Empty;

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // 设置文件过滤器（按需修改）
                openFileDialog.Filter = "魔兽主程序Wow.exe|Wow.exe|所有文件|*.*";

                // 设置对话框标题
                openFileDialog.Title = "选择文件";

                // 是否允许多选
                openFileDialog.Multiselect = false;

                // 设置初始目录（可选）
                openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                // 显示对话框并判断结果
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // 获取选择的文件路径
                    string selectedFilePath = openFileDialog.FileName;

                    var checkResult = ValidFilePath(selectedFilePath);
                    if (checkResult == ValidResultEnum.Error)
                    {
                        MessageBox.Show("""您选择了错误的文件路径，请选择以"_retail_\Wow.exe"结尾的魔兽主程序""");
                        return;
                    }
                    else if (checkResult == ValidResultEnum.Judge)
                    {
                        DialogResult dialogResult = MessageBox.Show(
                            $"""
                             您可能选择错误的路径，比如说选择到了怀旧服程序的路径，请您检查，您选择的路径如下:
                             {selectedFilePath}
                             """,
                            @"确认路径正确",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question // 显示问号图标
                        );
                        if (dialogResult == DialogResult.Yes)
                        {
                            ConfirmedFilePath(selectedFilePath);
                        }

                        return;
                    }
                    else
                    {
                        ConfirmedFilePath(selectedFilePath);
                    }
                }
            }
        }

        private void ConfirmedFilePath(string selectedFilePath)
        {
            // 显示路径（示例：在TextBox中显示）
            txtFilePath.Text = selectedFilePath;
        }

        /// <summary>
        /// 验证文件路径是否合法
        /// </summary>
        /// <param name="selectedFilePath"></param>
        /// <returns></returns>
        private ValidResultEnum ValidFilePath(string selectedFilePath)
        {
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                return ValidResultEnum.Error;
            }

            if (selectedFilePath.EndsWith("_retail_\\Wow.exe"))
            {
                return ValidResultEnum.Success;
            }
            else if (selectedFilePath.EndsWith("Wow.exe"))
            {
                return ValidResultEnum.Judge;
            }
            else
            {
                return ValidResultEnum.Error;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilePath.Text))
            {
                MessageBox.Show("""请选择以"_retail_\Wow.exe"结尾的魔兽主程序路径""");
                return;
            }

            _selectedFilePath = txtFilePath.Text;
            if (!File.Exists(_selectedFilePath))
            {
                MessageBox.Show("""请选择以"_retail_\Wow.exe"结尾的魔兽主程序路径，该路径不合法""");
                return;
            }

            var handleFiles = FileHandler.HandleFiles(_selectedFilePath);
            var directories = handleFiles.Select(x => new PathInfo { Text = GetShowName(x), Value = x }).ToList();
            directories = directories.Where(x => x.Text != "SavedVariables").ToList();
            if (directories.Count == 0)
            {
                MessageBox.Show("""请选择以"_retail_\Wow.exe"结尾的魔兽主程序路径，该路径下不存在WTF文件夹""");
                return;
            }

            // 动态生成一个列表让用户选择，把这些 handleFiles 在 显示出来，后面还要用户自己勾选
            var listBox = listBox1;
            // 定义显示名称和实际内容
            listBox.DisplayMember = "Text";
            listBox.ValueMember = "Value";
            listBox.DataSource =
                new BindingSource(directories, null);
            listBox.SelectionMode = SelectionMode.MultiSimple;

            listBox.Show();

            WriteConfig();
        }

        private string GetShowName(string s)
        {
            var fileName = Path.GetFileName(s);
            if (fileName.Contains("#"))
            {
                // 把#前面的替换成 Wow
                return fileName.Replace(fileName.Split('#')[0], "Wow");
            }

            return fileName;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                button2_Click(null, null);
                return;
            }

            if (listBox1.SelectedItems.Count == 0)
            {
                MessageBox.Show("""请选择要处理的账号，可以全选、多选""");
                return;
            }

            var listBox1SelectedItems = listBox1.SelectedItems.Cast<PathInfo>().ToList();
            FileHandler.SortList(listBox1SelectedItems);
        }

        private enum ValidResultEnum
        {
            Error = 0,
            Success = 1,
            Judge = 2,
        }
    }
}