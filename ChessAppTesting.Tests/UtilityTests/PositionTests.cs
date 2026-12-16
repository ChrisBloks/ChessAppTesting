using System;
using System.Collections.Generic;
using System.Text;
using ChessAppTesting.Structs;

namespace ChessAppTesting.Tests.UtilityTests
{
    public class PositionTests
    {
        // Create Position from coordinates
        [Theory]
        [InlineData("a1", 0, 0)]
        [InlineData("c6", 2, 5)]
        [InlineData("f2", 5, 1)]
        [InlineData("f6", 5, 5)]
        [InlineData("k9", 10, 8)]
        public void ConvertStringToCoordinates(string input, int posX, int posY)
        {
            Assert.Equal(new Position(posX, posY), new Position(input));
        }

        // Convert to coordinates and back
        [Theory]
        [InlineData("a1")]
        [InlineData("c6")]
        [InlineData("f2")]
        [InlineData("f6")]
        [InlineData("k9")]
        public void ConversionBetweenStringAndPositionRoundTrip(string coords)
        {
            var roundTripString = new Position(coords).ToString();
            Assert.True(
                coords == roundTripString,
                $"{coords} is not equal to {roundTripString}");

        }

        // Adding MoveDeltas to a Position

        // Calculate the Delta between two positions
    }
}
