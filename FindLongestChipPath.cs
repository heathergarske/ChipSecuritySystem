using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChipSecuritySystem
{
    public static class FindLongestChipPath
    {
        public static List<ColorChip> Solve(List<ColorChip> chips)
        {
            List<ColorChip> longestPath = new List<ColorChip>();

            if (chips == null || chips.Count == 0)
            {
                return longestPath;
            }

            // Group chip indices by their starting color for faster lookups
            Dictionary<Color, List<int>> adjacencyMap = new Dictionary<Color, List<int>>();
            for (int i = 0; i < chips.Count; i++)
            {
                Color start = chips[i].StartColor;
                if (!adjacencyMap.ContainsKey(start))
                {
                    adjacencyMap[start] = new List<int>();
                }
                adjacencyMap[start].Add(i);
            }

            bool[] visited = new bool[chips.Count];
            List<ColorChip> currentPath = new List<ColorChip>();

            DfsBacktrack(Color.Blue, Color.Green, chips, adjacencyMap, visited, currentPath, ref longestPath);

            return longestPath;
        }

        private static void DfsBacktrack(
            Color currentColor,
            Color targetColor,
            List<ColorChip> chips,
            Dictionary<Color, List<int>> adjacencyMap,
            bool[] visited,
            List<ColorChip> currentPath,
            ref List<ColorChip> longestPath)
        {
            // Check if sequence is found & if the current path is > than the longest path.
            // TRUE: Update longest path to Current Path
            if (currentColor == targetColor && currentPath.Count > longestPath.Count)
            {
                longestPath = new List<ColorChip>(currentPath);
            }

            // Check if we are already using all the chips
            int remainingChips = chips.Count - currentPath.Count;
            if (currentPath.Count + remainingChips <= longestPath.Count)
            {
                return;
            }

            // Check that there are chips start with the current color
            if (!adjacencyMap.ContainsKey(currentColor))
            {
                return;
            }

            HashSet<Color> triedNextColors = new HashSet<Color>();

            foreach (int chipIndex in adjacencyMap[currentColor])
            {
                if (visited[chipIndex])
                {
                    continue;
                }

                ColorChip chip = chips[chipIndex];

                if (!triedNextColors.Add(chip.EndColor))
                {
                    continue;
                }

                visited[chipIndex] = true;
                currentPath.Add(chip);

                // Continue exploring
                DfsBacktrack(chip.EndColor, targetColor, chips, adjacencyMap, visited, currentPath, ref longestPath);

                // Once a branch hits a dead end, or finishes checking paths from Color.Green
                // it will remove the last chip and reset visited[chipIndex] = false
                // so the chip can be reused in different combinations.
                currentPath.RemoveAt(currentPath.Count - 1);
                visited[chipIndex] = false;
            }
        }
    }

}
