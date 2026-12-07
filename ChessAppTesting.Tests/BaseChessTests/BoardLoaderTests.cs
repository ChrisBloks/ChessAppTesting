using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Tests.BaseChessTests
{
    public class BoardLoaderTests
    {

        [Fact]
        public void BoardLoader_FailsOnInvalidLineFormat()
        {
            string file = BoardLoaderHelper.PathFor("InvalidLineFormat.csv");

            Assert.False(
                BoardLoader.TryLoadFromCSV(
                    csvFilePath: file,
                    out _,
                    out _)
                );
        }

        [Fact]
        public void BoardLoader_FailsOnInvalidColour()
        {
            string file = BoardLoaderHelper.PathFor("InvalidColour.csv");

            Assert.False(
                BoardLoader.TryLoadFromCSV(
                    csvFilePath: file,
                    out _,
                    out _)
                );
        }

        [Fact]
        public void BoardLoader_FailsOnInvalidPieceType()
        {
            string file = BoardLoaderHelper.PathFor("InvalidPieceType.csv");

            Assert.False(
                BoardLoader.TryLoadFromCSV(
                    csvFilePath: file,
                    out _,
                    out _)
                );
        }

        [Fact]
        public void BoardLoader_CannotPlacePieceOnOccupiedSquare()
        {
            string file = BoardLoaderHelper.PathFor("PlaceOnOccupiedSquare.csv");

            Assert.False(
                BoardLoader.TryLoadFromCSV(
                    csvFilePath: file,
                    out _,
                    out _)
                );
        }

        [Fact]
        public void BoardLoader_CanPlaceBlackPieces()
        {
            string file = BoardLoaderHelper.PathFor("PlaceBlackPieces.csv");


            Assert.True(
                BoardLoader.TryLoadFromCSV(
                    csvFilePath: file,
                    out _,
                    out string error),
                error);
        }

        [Fact]
        public void BoardLoader_CanPlaceWhitePieces()
        {
            string file = BoardLoaderHelper.PathFor("PlaceWhitePieces.csv");

            Assert.True(
                BoardLoader.TryLoadFromCSV(
                    csvFilePath: file,
                    out _,
                    out string error),
                error);
        }

        [Fact]
        public void BoardLoader_CanPlaceBishops()
        {
            string file = BoardLoaderHelper.PathFor("PlaceBishops.csv");

            Assert.True(
                BoardLoader.TryLoadFromCSV(
                    csvFilePath: file,
                    out _,
                    out string error),
                error);
        }

        [Fact]
        public void BoardLoader_CanPlaceRooks()
        {
            string file = BoardLoaderHelper.PathFor("PlaceBishops.csv");

            Assert.True(
                BoardLoader.TryLoadFromCSV(
                    csvFilePath: file,
                    out _,
                    out string error),
                error);
        }

        [Fact]
        public void BoardLoader_CanPlaceKnights()
        {
            string file = BoardLoaderHelper.PathFor("PlaceKnights.csv");

            Assert.True(
                BoardLoader.TryLoadFromCSV(
                    csvFilePath: file,
                    out _,
                    out string error),
                error);
        }

        [Fact]
        public void BoardLoader_CanPlaceQueens()
        {
            string file = BoardLoaderHelper.PathFor("PlaceQueens.csv");

            Assert.True(
                BoardLoader.TryLoadFromCSV(
                    csvFilePath: file,
                    out _,
                    out string error),
                error);
        }
    }
}

