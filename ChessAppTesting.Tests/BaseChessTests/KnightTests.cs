using ChessAppTesting.Enums;
using ChessAppTesting.Pieces;
using ChessAppTesting.Structs;
using ChessAppTesting.Records;
using System;
using System.Collections.Generic;
using System.Text;
using ChessAppTesting.ChessBoards;

namespace ChessAppTesting.Tests.BaseChessTests
{
    public class KnightTests
    {
        [Fact]
        public void WhiteKnight_isAddedToBoard()
        {
            GameError error;
            BaseChessBoard board = new BaseChessBoard(4, 4);
            var knight = new Knight(board, TeamColor.White, (0, 0));

            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (0, 0),
                    piece: out ChessPiece? mystery_piece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(knight, mystery_piece);
        }

        public static TheoryData<int, int> KnightMoves => new()
        {
            {-1, 2},
            {1, 2},
            {2, 1},
            {2, -1},
            {-1, -2},
            {1, -2},
            {-2, -1},
            {-2, 1 }
        };

        [Theory]
        [MemberData(nameof(KnightMoves))]
        public void WhiteKnight_CanMoveAround(int dx, int dy)
        {
            MoveResult result;
            BaseChessBoard board = new BaseChessBoard(5, 5);
            var knight = new Knight(board, TeamColor.White, (2, 2));

            Assert.True(
                knight.TryRegularMove((dx, dy), out result),
                result.Message);
        }

        public static TheoryData<int, int> IllegalKnightMoves => new()
        {
            {-2, 2},
            {1, 1},
            {2, 2},
            {3, 3},
            {-3, 1},
            {-2, -5},
            {-1, -1},
            {-3, 1 }
        };

        [Theory]
        [MemberData(nameof(IllegalKnightMoves))]
        public void WhiteKnight_CannotDoIllegalMoves(int dx, int dy)
        {
            MoveResult result;
            BaseChessBoard board = new BaseChessBoard(7, 7);
            var knight = new Knight(board, TeamColor.White, (3, 3));

            Assert.False(
                knight.TryRegularMove((dx, dy), out result),
                result.Message);
        }

        [Fact]
        public void WhiteKnight_CanTakeEnemyPieces()
        {
            MoveResult result;
            BaseChessBoard board = new BaseChessBoard(3, 3);
            var knight = new Knight(board, TeamColor.White, (0, 0));

            Position[] enemyPiecePositions = [(1, 2), (2, 0), (0, 1)];

            foreach (Position pos in enemyPiecePositions)
                _ = new Pawn(board, TeamColor.Black, pos);

            MoveDelta[] moves = [(1, 2), (1, -2), (-2, 1)];
            foreach (MoveDelta move in moves)
                Assert.True(
                    knight.TryRegularMove(move, out result),
                    result.Message);
        }

        [Fact]
        public void WhiteKnight_CannotTakeOwnPieces()
        {
            MoveResult result;
            BaseChessBoard board = new BaseChessBoard(3, 3);
            var knight = new Knight(board, TeamColor.White, (0, 0));

            Position[] enemyPiecePositions = [(1, 2), (2, 1)];

            foreach (Position pos in enemyPiecePositions)
                _ = new Pawn(board, TeamColor.White, pos);

            MoveDelta[] moves = [(1, 2), (2, 1)];
            foreach (MoveDelta move in moves)
                Assert.False(
                    knight.TryRegularMove(move, out result),
                    result.Message);
        }
    }
}
