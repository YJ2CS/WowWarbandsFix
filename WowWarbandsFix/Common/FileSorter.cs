namespace WowWarbandsFix.Common;

public class FileSorter
{
    public void SortAndRenumber(string filePath)
    {
        // 读取文件所有行
        string[] allLines = File.ReadAllLines(filePath);
        var items = new List<Item>();

        var versionInfo = allLines[0].Trim();
        var checkVersionInfo = CheckVersionInfo(versionInfo, out var version);
        if (!checkVersionInfo)
        {
            return;
        }

        // 解析每一行
        foreach (string line in allLines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // 找到最后一个空格位置
            int lastSpaceIndex = line.LastIndexOf(' ');
            if (lastSpaceIndex < 0)
                continue; // 跳过无效行

            // 分割数据和序号
            string prefix = line.Substring(0, lastSpaceIndex).Trim();
            string orderStr = line.Substring(lastSpaceIndex + 1).Trim();

            string id;
            string partName;
            if (version == "1")
            {
                id = string.Empty;
                partName = prefix;
            }
            else if (version == "2")
            {
                // 提取ID和零件名（适应零件名中含空格的情况）
                int firstSpaceIndex = prefix.IndexOf(' ');
                if (firstSpaceIndex < 0)
                    continue; // 跳过无效行

                id = prefix.Substring(0, firstSpaceIndex);
                partName = prefix.Substring(firstSpaceIndex + 1).Trim();
            }
            else
            {
                continue;
            }


            // 解析序号
            if (int.TryParse(orderStr, out int originalOrder))
            {
                items.Add(new Item
                {
                    Version = version,
                    RawLine = line,
                    Id = id,
                    PartName = partName,
                    OriginalOrder = originalOrder
                });
            }
        }

        // 按原始序号排序（序号相同的按ID升序）
        var sortedItems = items
            .OrderBy(item => item.OriginalOrder)
            .ThenBy(item => item.Id)
            .ToList();

        // 生成重新编号的新行（从1开始连续编号）
        int newOrder = 1;
        var newLines = new List<string>();
        newLines.Add($"{versionInfo}");
        foreach (var item in sortedItems)
        {
            if (version == "1")
            {
                newLines.Add($"{item.PartName} {newOrder}");
            }
            else if (version == "2")
            {
                newLines.Add($"{item.Id} {item.PartName} {newOrder}");
            }

            newOrder++;
        }

        // 写入原文件（覆盖），如需备份可修改路径
        File.WriteAllLines(filePath, newLines);
    }

    /// <summary>
    /// 检查版本信息
    /// </summary>
    /// <param name="versionInfo"></param>
    /// <param name="version"></param>
    /// <returns></returns>
    private bool CheckVersionInfo(string versionInfo, out string version)
    {
        if (!versionInfo.StartsWith("Version"))
        {
            version = string.Empty;
            return false;
        }

        var strings = versionInfo.Split(":", StringSplitOptions.RemoveEmptyEntries);
        if (strings.Length != 2)
        {
            version = string.Empty;
            return false;
        }

        version = strings[1].Trim();
        return true;
    }

    private class Item
    {
        public string RawLine { get; set; }
        public string Id { get; set; }
        public string PartName { get; set; }
        public int OriginalOrder { get; set; }
        public string Version { get; set; }
    }
}