namespace WowWarbandsFix
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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
            // 获取该文件对应的文件夹
            
        }

        private enum ValidResultEnum
        {
            Error = 0,
            Success = 1,
            Judge = 2,
        }
    }
}