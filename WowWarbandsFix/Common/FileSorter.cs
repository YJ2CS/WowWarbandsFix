using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FileSorter.Helper;


public class FileSorter
{
    public void SortAndRenumber(string filePath)
    {
        // 读取文件所有行
        string[] allLines = File.ReadAllLines(filePath);
        var items = new List<Item>();

        // 解析每一行
        foreach (string line in allLines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // 找到最后一个空格位置
            int lastSpaceIndex = line.LastIndexOf(' ');
            if (lastSpaceIndex < 0)
                continue;  // 跳过无效行

            // 分割数据和序号
            string prefix = line.Substring(0, lastSpaceIndex).Trim();
            string orderStr = line.Substring(lastSpaceIndex + 1).Trim();

            // 提取ID和零件名（适应零件名中含空格的情况）
            int firstSpaceIndex = prefix.IndexOf(' ');
            if (firstSpaceIndex < 0)
                continue;  // 跳过无效行

            string id = prefix.Substring(0, firstSpaceIndex);
            string partName = prefix.Substring(firstSpaceIndex + 1).Trim();

            // 解析序号
            if (int.TryParse(orderStr, out int originalOrder))
            {
                items.Add(new Item
                {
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
        foreach (var item in sortedItems)
        {
            newLines.Add($"{item.Id} {item.PartName} {newOrder}");
            newOrder++;
        }

        // 写入原文件（覆盖），如需备份可修改路径
        File.WriteAllLines(filePath, newLines);
    }

    private class Item
    {
        public string RawLine { get; set; }
        public string Id { get; set; }
        public string PartName { get; set; }
        public int OriginalOrder { get; set; }
    }
}
