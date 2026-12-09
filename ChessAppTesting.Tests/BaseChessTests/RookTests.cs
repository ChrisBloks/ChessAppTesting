using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.GUI;
using ChessAppTesting.Pieces;
using ChessAppTesting.Records;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ChessAppTesting.Tests.BaseChessTests
{
    public class RookTests
    {
        [Fact]
        public void Rook_IsAddedToBoard()
        {
            BaseChessBoard board = new BaseChessBoard(2, 2);
            var rook = new Rook(
                board: board,
                teamColor: TeamColor.White,
                position: (0, 0));

            Assert.True(
                board.TryGetPieceAtPosition(
                    (0, 0),
                        out ChessPiece? mystery_piece,
                        out GameError error),
                    GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mystery_piece);
        }

        [Fact]
        public void Rook_CanMoveOrthogonallyInAllDirections()
        {
            GameError error;
            MoveDelta moveDelta;
            ChessPiece? mysteryPiece;

            BaseChessBoard board = new BaseChessBoard(5, 5);
            var rook = new Rook(
                board: board,
                teamColor: TeamColor.White,
                position: (0, 0));

            // First move
            moveDelta = (4, 0);
            rook.TryRegularMove(
                moveDelta: moveDelta,
                result: out _);

            Assert.Equal((4, 0), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (4, 0),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);

            // Second move
            moveDelta = (0, 4);
            rook.TryRegularMove(
                moveDelta: moveDelta,
                result: out _);

            Assert.Equal((4, 4), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (4, 4),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);

            // Third move
            moveDelta = (-4, 0);
            rook.TryRegularMove(
                moveDelta: moveDelta,
                result: out _);

            Assert.Equal((0, 4), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (0, 4),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);

            // Fourth move
            moveDelta = (0, -4);
            rook.TryRegularMove(
                moveDelta: moveDelta,
                result: out _);

            Assert.Equal((0, 0), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (0, 0),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);
        }

        [Fact]
        public void Rook_CannotMoveDiagonallyInAnyDirection()
        {
            MoveDelta moveDelta;

            BaseChessBoard board = new BaseChessBoard(5, 5);
            var rook = new Rook(
                board: board,
                teamColor: TeamColor.White,
                position: (2, 2));

            // First move
            moveDelta = (1, 1);
            Assert.False(rook.TryRegularMove(
                 moveDelta: moveDelta,
                 result: out _));
            Assert.Equal((2, 2), rook.Position);

            moveDelta = (1, -1);
            Assert.False(rook.TryRegularMove(
                 moveDelta: moveDelta,
                 result: out _));
            Assert.Equal((2, 2), rook.Position);

            moveDelta = (-1, -1);
            Assert.False(rook.TryRegularMove(
                 moveDelta: moveDelta,
                 result: out _));
            Assert.Equal((2, 2), rook.Position);

            moveDelta = (-2, 2);
            Assert.False(rook.TryRegularMove(
                 moveDelta: moveDelta,
                 result: out _));
            Assert.Equal((2, 2), rook.Position);

        }

        [Fact]
        public void Rook_IsBlockedByOtherPieces()
        {
            GameError error;
            MoveDelta moveDelta;
            ChessPiece? mysteryPiece;

            BaseChessBoard board = new BaseChessBoard(7, 7);
            var rook = new Rook(
                board: board,
                teamColor: TeamColor.White,
                position: (3, 3));

            // Add pawns at (4,4), (5,1), (1, 1), (2,4)
            (int x, int y)[] pawnPositions = [(4, 3), (3, 4), (3, 1), (2, 3)];
            for (int i = 0; i < 4; i++)
            {
                new Pawn(
                    board: board,
                    teamColor: i % 2 == 0 ? TeamColor.White : TeamColor.Black,
                    position: pawnPositions[i]);
                Assert.True(
                    board.TryGetPieceAtPosition(
                        position: pawnPositions[i],
                        piece: out mysteryPiece,
                        error: out error),
                    GameErrorExtensions.ToString(error));
            }

            ConsoleGui.Instance.DisplayBoard(board);


            // First move
            moveDelta = (0, 2);
            Assert.False(rook.TryRegularMove(
                moveDelta: moveDelta,
                result: out _));
            Assert.Equal((3, 3), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (3, 3),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);

            // second move
            moveDelta = (3, 0);
            Assert.False(rook.TryRegularMove(
                moveDelta: moveDelta,
                result: out _));
            Assert.Equal((3, 3), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (3, 3),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);

            // third move
            moveDelta = (-3, 0);
            Assert.False(rook.TryRegularMove(
                moveDelta: moveDelta,
                result: out _));
            Assert.Equal((3, 3), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (3, 3),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);

            // Fourth move
            moveDelta = (0, -3);
            Assert.False(rook.TryRegularMove(
                moveDelta: moveDelta,
                result: out _));
            Assert.Equal((3, 3), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (3, 3),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);
        }

        [Fact]
        public void Rook_CanTakeEnemyPieces()
        {
            GameError error;
            MoveResult result;
            MoveDelta moveDelta;
            ChessPiece? mysteryPiece;

            BaseChessBoard board = new BaseChessBoard(5, 5);
            var rook = new Rook(
                board: board,
                teamColor: TeamColor.White,
                position: (0, 0));

            (int x, int y)[] pawnPositions = [(3, 0), (3, 4)];
            for (int i = 0; i < 2; i++)
            {
                new Pawn(
                    board: board,
                    teamColor: TeamColor.Black,
                    position: pawnPositions[i]);
                Assert.True(
                    board.TryGetPieceAtPosition(
                        position: pawnPositions[i],
                        piece: out mysteryPiece,
                        error: out error),
                    GameErrorExtensions.ToString(error));
            }
            Assert.Equal(3, board.Pieces.Count);

            moveDelta = (3, 0);
            Assert.True(
                rook.TryRegularMove(
                    moveDelta: moveDelta,
                    result: out result),
                result.Message);
            Assert.Equal((3, 0), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (3, 0),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);
            Assert.Equal(2, board.Pieces.Count);

            moveDelta = (0, 4);
            Assert.True(
                rook.TryRegularMove(
                    moveDelta: moveDelta,
                    result: out result),
                result.Message);
            Assert.Equal((3, 4), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (3, 4),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);
            Assert.Single(board.Pieces);
        }

        [Fact]
        public void Rook_CannotTakeOwnPieces()
        {
            GameError error;
            MoveResult result;
            MoveDelta moveDelta;
            ChessPiece? mysteryPiece;

            BaseChessBoard board = new BaseChessBoard(5, 5);
            var rook = new Rook(
                board: board,
                teamColor: TeamColor.White,
                position: (3, 3));

            (int x, int y)[] pawnPositions = [(1,3), (3, 2)];
            for (int i = 0; i < 2; i++)
            {
                new Pawn(
                    board: board,
                    teamColor: TeamColor.White,
                    position: pawnPositions[i]);
                Assert.True(
                    board.TryGetPieceAtPosition(
                        position: pawnPositions[i],
                        piece: out mysteryPiece,
                        error: out error),
                    GameErrorExtensions.ToString(error));
            }
            Assert.Equal(3, board.Pieces.Count());

            moveDelta = (-3, 0);
            Assert.False(
                rook.TryRegularMove(
                    moveDelta: moveDelta,
                    result: out result),
                result.Message);
            Assert.Equal((3, 3), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (3, 3),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);
            Assert.Equal(3, board.Pieces.Count);

            moveDelta = (0, -2);
            Assert.False(
                rook.TryRegularMove(
                    moveDelta: moveDelta,
                    result: out result),
                result.Message);
            Assert.Equal((3, 3), rook.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (3, 3),
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(rook, mysteryPiece);
            Assert.Equal(3, board.Pieces.Count);
        }

        // ========================================
        // Getting all legal moves
        // ========================================
        public static TheoryData<Position, Position[], Position[], Position[]> WhiteRookCases => new()
        {
            {(3,3),
            [(3,6)],
            [(4,3), (3,1), (2,4)],
            [(0,3), (1,3), (2,3), (3,4), (3,5), (4,3), (3,2), (3,1)]}
        };

        [Theory]
        [MemberData(nameof(WhiteRookCases))]
        public void WhiteRook_GetsAllLegalMoves(
            Position startPos,
            Position[] friendlyPiecePositions,
            Position[] enemyPiecePositions,
            Position[] ExpectedMoveToPositions)
        {
            BaseChessBoard board = new BaseChessBoard(8, 8);
            Rook rook = new Rook(board, TeamColor.White, startPos);

            foreach (Position pos in friendlyPiecePositions)
                _ = new Pawn(board, TeamColor.White, pos);

            foreach (Position pos in enemyPiecePositions)
                _ = new Pawn(board, TeamColor.Black, pos);

            Assert.Equivalent(ExpectedMoveToPositions, rook.GetLegalMoves());
        }
    }
}
