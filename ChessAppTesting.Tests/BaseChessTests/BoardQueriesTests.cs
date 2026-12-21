using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.Factories;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Tests.BaseChessTests
{
    public class BoardQueriesTests
    {
        // 8/8/2q5/8/1n2b3/8/2P2Q2/1K6 w - - 1 1
        private static BaseChessBoard CreateTestBoard()
        {
            BaseChessBoard board = new();

            (PieceType, Position)[] blackPieces = 
                [(PieceType.Knight, "B4"),
                 (PieceType.Queen, "C6"),
                 ( PieceType.Bishop, "E4")];

            (PieceType, Position)[] whitePieces =
                [(PieceType.Pawn, "C2"),
                 (PieceType.Queen, "F2"),
                 (PieceType.King, "B1")];
                

            foreach ((PieceType t, Position p) in blackPieces)
                PieceFactory.Create(board, t, TeamColor.Black, p);

            foreach ((PieceType t, Position p) in whitePieces)
                PieceFactory.Create(board, t, TeamColor.White, p);

            return board;
        }
        
        public static TheoryData<int, int, bool> PositionsAttackedByBlack => new()
        {
            {3, 4, true},
            {2, 1, true},
            {4, 3, true},
            {2, 5, true},
            {1, 0, false},
            {0, 2, false},
        };

        [Theory]
        [MemberData(nameof(PositionsAttackedByBlack))]
        public void IsSquareAttackedByBlackOnRealBoard(int xPos, int yPos, bool attacked)
        {
            BaseChessBoard board = CreateTestBoard();
            bool actual = board.IsSquareAttacked((xPos, yPos), TeamColor.Black);
            if (attacked)
                Assert.True(actual, $"Expected ({new Position(xPos, yPos)}) to be attacked by Black");
            else
                Assert.False(actual, $"Expected ({new Position(xPos, yPos)}) NOT to be attacked by Black");
        }

        public static TheoryData<int, int, bool> PositionsAttackedByWhite => new()
        {
            {3, 4, false},
            {6, 5, false},
            {5, 5, true},
            {2, 1, true},
            {5, 1, false},
            {1, 2, true},
            {3, 2, true},
            {1, 0, false},
            {1, 1, true},
            {3, 0, false},
        };

        [Theory]
        [MemberData(nameof(PositionsAttackedByWhite))]
        public void IsSquareAttackedByWhiteOnRealBoard(int xPos, int yPos, bool attacked)
        {
            BaseChessBoard board = CreateTestBoard();
            bool actual = board.IsSquareAttacked((xPos, yPos), TeamColor.White);
            if (attacked)
                Assert.True(actual, $"Expected ({new Position(xPos, yPos)}) to be attacked by White");
            else
                Assert.False(actual, $"Expected ({new Position(xPos, yPos)}) NOT to be attacked by White");
        }

        [Theory]
        [InlineData("b1", "a2")]
        [InlineData("c2", "c3")]
        [InlineData("c2", "c4")]
        public void LeavesWhiteKingInCheck(string fromPosition, string toPosition)
        {
            BaseChessBoard board = CreateTestBoard();
            Assert.True(board.LeavesKingInCheck((fromPosition, toPosition), TeamColor.White),
                $"Move {fromPosition} to {toPosition} did not register as leaving the king in check");
        }

    }
}
