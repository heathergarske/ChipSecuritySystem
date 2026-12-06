using System.Collections.Generic;
using System.Drawing;
using Xunit;

namespace ChipSecuritySystem.Tests
{
    public class FindLongestChipPathTests
    {

        [Fact]
        public void Solve_EmptyList_ReturnsEmptyList()
        {
            List<ColorChip> chips = new List<ColorChip>();

            List<ColorChip> result = FindLongestChipPath.Solve(chips);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void Solve_SingleDirectBlueToGreenChip_ReturnsSingleChip()
        {
            var expectedChip = new ColorChip(Color.Blue, Color.Green);
            var chips = new List<ColorChip> { expectedChip };

            List<ColorChip> result = FindLongestChipPath.Solve(chips);

            Assert.Single(result);
            Assert.Equal(Color.Blue, result[0].StartColor);
            Assert.Equal(Color.Green, result[0].EndColor);
        }

        [Fact]
        public void Solve_NoValidPathToGreen_ReturnsEmptyList()
        {
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Blue, Color.Red),
                new ColorChip(Color.Red, Color.Yellow),
                new ColorChip(Color.Purple, Color.Green) // Unreachable
            };

            List<ColorChip> result = FindLongestChipPath.Solve(chips);

            Assert.Empty(result);
        }

        [Fact]
        public void Solve_NoChipStartsWithBlue_ReturnsEmptyList()
        {
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Red, Color.Yellow),
                new ColorChip(Color.Yellow, Color.Green)
            };

            List<ColorChip> result = FindLongestChipPath.Solve(chips);

            Assert.Empty(result);
        }

        [Fact]
        public void Solve_MultipleValidPaths_ReturnsLongestPath()
        {
            // Short path: Blue -> Green (1 chip)
            // Long path: Blue -> Red -> Yellow -> Green (3 chips)
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Blue, Color.Green),
                new ColorChip(Color.Blue, Color.Red),
                new ColorChip(Color.Red, Color.Yellow),
                new ColorChip(Color.Yellow, Color.Green)
            };

            List<ColorChip> result = FindLongestChipPath.Solve(chips);

            Assert.Equal(3, result.Count);
            Assert.Equal(Color.Blue, result[0].StartColor);
            Assert.Equal(Color.Red, result[0].EndColor);
            Assert.Equal(Color.Red, result[1].StartColor);
            Assert.Equal(Color.Yellow, result[1].EndColor);
            Assert.Equal(Color.Yellow, result[2].StartColor);
            Assert.Equal(Color.Green, result[2].EndColor);
        }

        [Fact]
        public void Solve_PathPassesThroughGreenAndContinues_FindsLongerPath()
        {
            // Path 1: Blue -> Green (1 chip)
            // Path 2: Blue -> Green -> Red -> Green (3 chips)
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Blue, Color.Green),
                new ColorChip(Color.Green, Color.Red),
                new ColorChip(Color.Red, Color.Green)
            };

            List<ColorChip> result = FindLongestChipPath.Solve(chips);

            Assert.Equal(3, result.Count);
            Assert.Equal(Color.Blue, result[0].StartColor);
            Assert.Equal(Color.Green, result[0].EndColor);
            Assert.Equal(Color.Green, result[1].StartColor);
            Assert.Equal(Color.Red, result[1].EndColor);
            Assert.Equal(Color.Red, result[2].StartColor);
            Assert.Equal(Color.Green, result[2].EndColor);
        }

        [Fact]
        public void Solve_WithCyclesAndSelfLoops_DoesNotInfiniteLoopAndUsesEachChipOnce()
        {
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Blue, Color.Red),
                new ColorChip(Color.Red, Color.Red),   // Self-loop
                new ColorChip(Color.Red, Color.Yellow),
                new ColorChip(Color.Yellow, Color.Red), // Cycle back to Red
                new ColorChip(Color.Red, Color.Green)
            };

            List<ColorChip> result = FindLongestChipPath.Solve(chips);

            // Optimal path uses all 5 chips:
            // Blue->Red, Red->Red, Red->Yellow, Yellow->Red, Red->Green
            Assert.Equal(5, result.Count);
            Assert.Equal(Color.Blue, result[0].StartColor);
            Assert.Equal(Color.Green, result[result.Count - 1].EndColor);
        }

        [Fact]
        public void Solve_DuplicateChipsAvailable_UsesBothDuplicatesIfHelpful()
        {
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Blue, Color.Red),
                new ColorChip(Color.Red, Color.Yellow),
                new ColorChip(Color.Yellow, Color.Red),
                new ColorChip(Color.Red, Color.Yellow), // Duplicate chip
                new ColorChip(Color.Yellow, Color.Green)
            };

            List<ColorChip> result = FindLongestChipPath.Solve(chips);

            // Uses all 5 chips: Blue->Red -> Yellow -> Red -> Yellow -> Green
            Assert.Equal(5, result.Count);
        }

        [Fact]
        public void Solve_DeadEndBranches_BacktracksProperly()
        {
            var chips = new List<ColorChip>
            {
                new ColorChip(Color.Blue, Color.Red),
                new ColorChip(Color.Red, Color.Orange),  // Dead end
                new ColorChip(Color.Orange, Color.Purple), // Dead end
                new ColorChip(Color.Red, Color.Green)    // Valid exit
            };

            List<ColorChip> result = FindLongestChipPath.Solve(chips);

            Assert.Equal(2, result.Count);
            Assert.Equal(Color.Blue, result[0].StartColor);
            Assert.Equal(Color.Red, result[0].EndColor);
            Assert.Equal(Color.Red, result[1].StartColor);
            Assert.Equal(Color.Green, result[1].EndColor);
        }
    }
}
