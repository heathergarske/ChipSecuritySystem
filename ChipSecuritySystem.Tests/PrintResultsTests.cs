using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace ChipSecuritySystem.Tests
{
    // Prevents parallel test execution from interfering with Console.Out redirection
    [Collection("ConsoleOutputTests")]
    public class PrintResultsTests
    {
        [Fact]
        public void Print_EmptyList_ThrowsInvalidChipSequenceException()
        {
            var emptyList = new List<ColorChip>();

            var ex = Assert.Throws<InvalidChipSequenceException>(
                () => PrintResults.Print(emptyList)
            );

            Assert.Equal(Constants.ErrorMessage, ex.Message);
        }

        [Fact]
        public void Print_NullList_ThrowsArgumentNullException()
        {
            // Current behavior: result.Any() throws ArgumentNullException when result is null
            Assert.Throws<ArgumentNullException>(
                () => PrintResults.Print(null)
            );
        }

        [Fact]
        public void Print_SingleChip_PrintsBlueChipAndGreen()
        {
            var chip = new ColorChip(Color.Blue, Color.Green);
            var chips = new List<ColorChip> { chip };

            var originalOut = Console.Out;
            using (var stringWriter = new StringWriter())
            {
                try
                {
                    Console.SetOut(stringWriter);

                    PrintResults.Print(chips);

                    string expectedOutput =
                        "Blue" + Environment.NewLine +
                        chip.ToString() + Environment.NewLine +
                        "Green" + Environment.NewLine;

                    Assert.Equal(expectedOutput, stringWriter.ToString());
                }
                finally
                {
                    Console.SetOut(originalOut);
                }
            }
        }

        [Fact]
        public void Print_MultipleChips_PrintsAllChipsInOrderBetweenBlueAndGreen()
        {
            var chip1 = new ColorChip(Color.Blue, Color.Red);
            var chip2 = new ColorChip(Color.Red, Color.Yellow);
            var chip3 = new ColorChip(Color.Yellow, Color.Green);
            var chips = new List<ColorChip> { chip1, chip2, chip3 };

            var originalOut = Console.Out;
            using (var stringWriter = new StringWriter())
            {
                try
                {
                    Console.SetOut(stringWriter);

                    PrintResults.Print(chips);

                    string expectedOutput =
                        "Blue" + Environment.NewLine +
                        chip1.ToString() + Environment.NewLine +
                        chip2.ToString() + Environment.NewLine +
                        chip3.ToString() + Environment.NewLine +
                        "Green" + Environment.NewLine;

                    Assert.Equal(expectedOutput, stringWriter.ToString());
                }
                finally
                {
                    Console.SetOut(originalOut);
                }
            }
        }
    }
}

