namespace WowWarbandsFix.Common;

public static class FileHandler
{
    /// <summary>
    /// 处理文件
    /// </summary>
    /// <param name="selectedFilePath"></param>
    /// <exception cref="InvalidOperationException"></exception>
    public static string[] HandleFiles(string selectedFilePath)
    {
        // 获取该文件对应的文件夹
        string folderPath = Path.GetDirectoryName(selectedFilePath) ??
                            throw new InvalidOperationException($"无法获取文件路径{selectedFilePath}");
        var accountPath = Path.Combine(folderPath, "WTF", "Account");
        if (!Directory.Exists(accountPath))
        {
            MessageBox.Show("""请选择以"_retail_\Wow.exe"结尾的魔兽主程序路径，该路径下不存在WTF文件夹""");
            return [];
        }

        // accountPath 下面有多个文件夹，获取他们，进行遍历
        var accountFolders = Directory.GetDirectories(accountPath);
        return accountFolders;
    }

    public static void SortList(List<Form1.PathInfo> listBox1SelectedItems)
    {
        foreach (var item in listBox1SelectedItems)
        {
            var filePath = Path.Combine(item.Value, "character-list-order.txt");
            var filePathBackup = Path.Combine(item.Value, $"character-list-order.txt.{DateTime.Now:yyyyMMddHHmmss}");
            var filePathOld = Path.Combine(item.Value, "character-list-order.old");
            var filePathOldBackup = Path.Combine(item.Value, $"character-list-order.old.{DateTime.Now:yyyyMMddHHmmss}");
            // 操作之前先把这些文件备份一下
            File.Copy(filePath, filePathBackup, true);
            File.Copy(filePathOld, filePathOldBackup, true);
            var sorter = new FileSorter();
            sorter.SortAndRenumber(filePath);
            File.Copy(filePath, filePathOld, true);
        }
    }
}