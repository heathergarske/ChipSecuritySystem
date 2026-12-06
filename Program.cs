using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChipSecuritySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            string[][] chipPairs = new string[][]
            {
            new string[] { "Blue", "Yellow" },
            new string[] { "Red", "Green" },
            new string[] { "Yellow", "Red" }
            };

            var chips = ColorChipFactory.CreateColorChipList(chipPairs);    
            var result = FindLongestChipPath.Solve(chips);

            PrintResults.Print(result);
        }
    }
}
