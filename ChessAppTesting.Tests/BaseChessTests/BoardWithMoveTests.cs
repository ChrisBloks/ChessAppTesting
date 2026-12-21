using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.Factories;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace ChessAppTesting.Tests.BaseChessTests
{
    public class BoardWithMoveTests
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

        [Theory]
        [InlineData("b1", 0, -1)]
        [InlineData("e4", 5, 5)]
        [InlineData("f2", 0, -3)]
        public void BoardWithMove_DoesNotAllowMovingOffTheBoard(string coords, int deltaX, int deltaY)
        {
            MoveDelta moveDelta = new(deltaX, deltaY);
            Move move = new(coords, moveDelta);
            BaseChessBoard board = CreateTestBoard();

            Assert.Throws<InvalidOperationException>(() => new BoardWithMove(board, move));
        }

        [Theory]
        [InlineData("c3", 0, 1)]
        [InlineData("e6", 5, 1)]
        [InlineData("g3", 0, 1)]
        public void BoardWithMove_FailsMoveWithoutPiece(string coords, int deltaX, int deltaY)
        {
            MoveDelta moveDelta = new(deltaX, deltaY);
            Move move = new(coords, moveDelta);
            BaseChessBoard board = CreateTestBoard();

            Assert.Throws<InvalidOperationException>(() => new BoardWithMove(board, move));
        }

        [Fact]
        public void BoardWithMove_WhiteTakesPieceAndIsAttacked()
        {
            // 8/8/8/8/8/r1b5/8/1N6 w - - 1 1
            BaseChessBoard board = new();
            (PieceType, TeamColor, Position)[] pieceInfos =
                [(PieceType.Rook, TeamColor.Black, "A3"),
                 (PieceType.Bishop, TeamColor.Black, "C3"),
                 (PieceType.Knight, TeamColor.White, "B1")];
            foreach (var pieceInfo in pieceInfos)
                PieceFactory.Create(board, pieceInfo);

            Assert.False(board.IsSquareAttacked("B1", TeamColor.Black),
                "B1 is incorrectly registered as attacked by black");
            BoardWithMove hypBoard = new(board, ("B1", "C3"));
            Assert.True(hypBoard.IsSquareAttacked("C3", TeamColor.Black));
        }


    }
}
