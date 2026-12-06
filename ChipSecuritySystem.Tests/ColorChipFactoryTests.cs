using System;
using System.Collections.Generic;
using Xunit;

namespace ChipSecuritySystem.Tests
{
    public class ColorChipFactoryTests
    {
        [Fact]
        public void CreateColorChipList_NullInput_ThrowsInvalidChipSequenceException()
        {
            var ex = Assert.Throws<InvalidChipSequenceException>(
                () => ColorChipFactory.CreateColorChipList(null)
            );

            Assert.Equal(Constants.ErrorMessage, ex.Message);
        }

        [Fact]
        public void CreateColorChipList_EmptyArray_ThrowsInvalidChipSequenceException()
        {
            string[][] emptyInput = new string[0][];

            var ex = Assert.Throws<InvalidChipSequenceException>(
                () => ColorChipFactory.CreateColorChipList(emptyInput)
            );

            Assert.Equal(Constants.ErrorMessage, ex.Message);
        }

        [Fact]
        public void CreateColorChipList_ValidColors_ReturnsExpectedColorChips()
        {
            string[][] input = new string[][]
            {
                new[] { "Blue", "Red" },
                new[] { "Red", "Yellow" },
                new[] { "Yellow", "Purple" },
                new[] { "Purple", "Green" }
            };

            List<ColorChip> result = ColorChipFactory.CreateColorChipList(input);

            Assert.Equal(4, result.Count);
            Assert.Equal(Color.Blue, result[0].StartColor);
            Assert.Equal(Color.Red, result[0].EndColor);
            Assert.Equal(Color.Red, result[1].StartColor);
            Assert.Equal(Color.Yellow, result[1].EndColor);
            Assert.Equal(Color.Yellow, result[2].StartColor);
            Assert.Equal(Color.Purple, result[2].EndColor);
            Assert.Equal(Color.Purple, result[3].StartColor);
            Assert.Equal(Color.Green, result[3].EndColor);
        }

        [Theory]
        [InlineData("blue", Color.Blue)]
        [InlineData("GREEN", Color.Green)]
        [InlineData("ReD", Color.Red)]
        [InlineData("  yellow  ", Color.Yellow)]
        [InlineData("\tPurple\n", Color.Purple)]
        // Note: This will fail until `case "Orange":` is changed to `case "ORANGE":`
        [InlineData("orange", Color.Orange)]
        public void CreateColorChipList_CaseInsensitiveAndWhitespace_ParsesCorrectly(string rawColor, Color expectedColor)
        {
            string[][] input = new string[][]
            {
                new[] { rawColor, "Blue" }
            };

            List<ColorChip> result = ColorChipFactory.CreateColorChipList(input);

            Assert.Single(result);
            Assert.Equal(expectedColor, result[0].StartColor);
        }

        [Theory]
        [InlineData("Black")]
        [InlineData("Cyan")]
        [InlineData("")]
        [InlineData("   ")]
        public void CreateColorChipList_InvalidColorName_ThrowsInvalidChipSequenceException(string invalidColor)
        {
            string[][] input = new string[][]
            {
                new[] { "Blue", invalidColor }
            };

            var ex = Assert.Throws<InvalidChipSequenceException>(
                () => ColorChipFactory.CreateColorChipList(input)
            );

            Assert.Equal(Constants.ErrorMessage, ex.Message);
        }

        [Fact]
        public void CreateColorChipList_NullColorElement_ThrowsNullReferenceException()
        {
            // Current behavior: color.Trim() throws NullReferenceException if an inner string is null
            string[][] input = new string[][]
            {
                new string[] { null, "Green" }
            };

            Assert.Throws<NullReferenceException>(
                () => ColorChipFactory.CreateColorChipList(input)
            );
        }

        [Fact]
        public void CreateColorChipList_MalformedInnerArrayLength_ThrowsIndexOutOfRangeException()
        {
            // Current behavior: chip[1] throws IndexOutOfRangeException if inner array has fewer than 2 items
            string[][] input = new string[][]
            {
                new[] { "Blue" }
            };

            Assert.Throws<IndexOutOfRangeException>(
                () => ColorChipFactory.CreateColorChipList(input)
            );
        }
    }
}

