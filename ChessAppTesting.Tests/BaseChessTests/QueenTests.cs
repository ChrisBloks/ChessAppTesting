using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.Pieces;
using ChessAppTesting.Records;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Tests.BaseChessTests
{
    public class QueenTests
    {
        [Fact]
        public void Queen_IsAddedToBoard()
        {
            BaseChessBoard board = new BaseChessBoard(2, 2);
            var queen = new Queen(
                board: board,
                teamColor: TeamColor.White,
                position: (0, 0));

            Assert.True(
                board.TryGetPieceAtPosition(
                    (0, 0),
                        out ChessPiece? mystery_piece,
                        out GameError error),
                    GameErrorExtensions.ToString(error));
            Assert.Equal(queen, mystery_piece);
        }

        public static TheoryData<MoveDelta[]> QueenMoves => new()
        {
            { [(1,1), (1,-1), (-1,-1), (-1, 1), (1,0), (0,-1), (-1,0), (0,1)]},
            { [(2,2), (2,-2), (-2,-2), (-2, 2), (2,0), (0,-2), (-2,0), (0,2)]}
        };

        [Theory]
        [MemberData(nameof(QueenMoves))]
        public void Queen_CanMoveDiagonallyAndOrthogonally(
            MoveDelta[] moves)
        {
            MoveResult result;
            BaseChessBoard board = new BaseChessBoard(8, 8);
            Queen queen = new Queen(board, TeamColor.White, (3, 3));

            foreach(MoveDelta moveDelta in moves)
            {
                Assert.True(
                    queen.TryRegularMove(
                        moveDelta,
                        out result),
                    result.Message);
            }
        }

        [Fact]
        public void Queen_IsBlockedByOtherPieces()
        {
            MoveResult result;

            BaseChessBoard board = new BaseChessBoard(8, 8);
            Queen queen = new Queen(board, TeamColor.White, (3, 3));

            (int x, int y)[] friendlyPawnPositions = [(5, 5), (4, 3), (6, 0), (3, 1)];
            (int x, int y)[] enemyPawnPositions = [(2, 2), (1, 3), (1, 5), (3, 4)];

            foreach (Position pos in friendlyPawnPositions)
                _ = new Pawn(board, TeamColor.White, pos);

            foreach (Position pos in enemyPawnPositions)
                _ = new Pawn(board, TeamColor.Black, pos);

            MoveDelta[] blockedMoves = [(2, 2), (2, 0), (-3, -3), (0, -3), (-2, -2), (-3, 0), (-3, -3), (0, -2)];
            foreach (MoveDelta move in blockedMoves)
                Assert.False(
                    queen.TryRegularMove(
                        move,
                        out result),
                    result.Message);
        }

        public static TheoryData<Position, Position[], Position[], Position[]> WhiteQueenCases => new()
        {
            {(3,3),
            [(5, 5), (4, 3), (6, 0), (3, 1)],
            [(2, 2), (1, 3), (1, 5), (3, 4)],
            [(4,4), (4,2), (5,1), (3,2), (2,2), (2,3), (1,3), (2,4), (1,5), (3,4)]}
        };

        [Theory]
        [MemberData(nameof(WhiteQueenCases))]
        public void WhiteQueen_GetsAllLegalMoves(
            Position startPos,
            Position[] friendlyPiecePositions,
            Position[] enemyPiecePositions,
            Position[] ExpectedMoveToPositions)
        {
            BaseChessBoard board = new BaseChessBoard(8, 8);
            Queen queen = new Queen(board, TeamColor.White, startPos);

            foreach (Position pos in friendlyPiecePositions)
                _ = new Pawn(board, TeamColor.White, pos);

            foreach (Position pos in enemyPiecePositions)
                _ = new Pawn(board, TeamColor.Black, pos);

            List<Position> foundPositions = queen.GetLegalMoves();
            Assert.Equivalent(ExpectedMoveToPositions, foundPositions);
        }
    }
}
