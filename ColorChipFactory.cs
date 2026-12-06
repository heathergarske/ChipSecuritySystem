using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChipSecuritySystem
{
    public static class ColorChipFactory
    {
        public static List<ColorChip> CreateColorChipList(string[][] colorChipSets)
        {
            var chips = new List<ColorChip>();
            
            if (colorChipSets == null || colorChipSets.Length == 0)
            {
                throw new InvalidChipSequenceException(Constants.ErrorMessage);
            }

            foreach (string[] chip in colorChipSets)
            {
                chips.Add(new ColorChip(
                    GetChipEnum(chip[0]), 
                    GetChipEnum(chip[1])
                ));
            }

            return chips;
        }

        private static Color GetChipEnum(string color)
        {
            switch (color.Trim().ToUpper())
            {
                case "BLUE":
                    return Color.Blue;
                case "GREEN":
                    return Color.Green;
                case "RED":
                    return Color.Red;
                case "YELLOW":
                    return Color.Yellow;
                case "PURPLE":
                    return Color.Purple;
                case "Orange":
                    return Color.Orange;
                default:
                    throw new InvalidChipSequenceException(Constants.ErrorMessage);
            }   
        }
    }
}
