using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChipSecuritySystem
{
    public static class PrintResults
    {
        public static void Print(List<ColorChip> result)
        {
            if (!result.Any())
            {
                throw new InvalidChipSequenceException(Constants.ErrorMessage);
            }
            else
            {
                Console.WriteLine("Blue");

                foreach (var chip in result)
                {
                    Console.WriteLine(chip.ToString());
                }

                Console.WriteLine("Green");
            }
        }
    }
}
