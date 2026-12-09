using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.Pieces;
using ChessAppTesting.Records;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ChessAppTesting.Tests.BaseChessTests
{
    public class PawnTests
    {
        [Fact]
        public void WhitePawn_IsAddedToBoard()
        {
            GameError error;
            BaseChessBoard board = new BaseChessBoard(5, 5);
            var pawn = new Pawn(board, TeamColor.White, (0, 1));

            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (0,1),
                    piece: out ChessPiece? mystery_piece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(pawn, mystery_piece);
        }

        [Fact]
        public void WhitePawn_CanForwardMove()
        {
            GameError error;
            BaseChessBoard board = new BaseChessBoard(5, 5);

            var pawn = new Pawn(board, TeamColor.White, (0, 1));
            pawn.TryRegularMove(moveDelta: (0, 1), out _);


            Assert.Equal((0, 2), pawn.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: pawn.Position,
                    piece: out ChessPiece? mystery_piece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(pawn, mystery_piece);
        }

        [Fact]
        public void BlackPawn_CanForwardMove()
        {
            GameError error;
            BaseChessBoard board = new BaseChessBoard(5, 5);

            var pawn = new Pawn(board, TeamColor.Black, (0, 4));
            pawn.TryRegularMove(moveDelta: (0, -1), out _);


            Assert.Equal((0, 3), pawn.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: pawn.Position,
                    piece: out ChessPiece? mystery_piece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(pawn, mystery_piece);
        }

        [Fact]
        public void WhitePawn_CanMoveForwardTwiceFromSecondRow()
        {
            MoveResult result;
            GameError error;
            BaseChessBoard board = new BaseChessBoard(5, 5);

            var pawn = new Pawn(board, TeamColor.White, (0, 1));
            Assert.True(
                pawn.TryRegularMove((0, 2), out result),
                result.Message);

            Assert.Equal((0, 3), pawn.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: pawn.Position,
                    piece: out ChessPiece? mystery_piece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(pawn, mystery_piece);
        }

        [Fact]
        public void BlackPawn_CanMoveForwardTwiceFromSecondToLastRow()
        {
            MoveResult result;
            GameError error;
            BaseChessBoard board = new BaseChessBoard(5, 5);

            var pawn = new Pawn(board, TeamColor.Black, (0, 4));
            Assert.True(
                pawn.TryRegularMove((0, -2), out result),
                result.Message);

            Assert.Equal((0, 2), pawn.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: pawn.Position,
                    piece: out ChessPiece? mystery_piece,
                    error: out error),
                GameErrorExtensions.ToString(error)); 
            Assert.Equal(pawn, mystery_piece);
        }



        [Fact]
        public void WhitePawn_IsBlockedByOtherPiece()
        {
            BaseChessBoard board = new BaseChessBoard(5, 5);
            var pawn = new Pawn(board, TeamColor.White, (0, 1));
            var other_pawn = new Pawn(board, TeamColor.White, (0, 2));

            Assert.False(pawn.TryRegularMove(moveDelta: (0, 1), out _));
            Assert.Equal(pawn.Position, (0, 1));
            Assert.Equal(other_pawn.Position, (0, 2));
        }

        [Fact]
        public void BlackPawn_IsBlockedByOtherPiece()
        {
            BaseChessBoard board = new BaseChessBoard(5, 5);
            var pawn = new Pawn(board, TeamColor.Black, (0, 4));
            var other_pawn = new Pawn(board, TeamColor.White, (0, 3));

            Assert.False(pawn.TryRegularMove(moveDelta: (0, 1), out _));
            Assert.Equal(pawn.Position, (0, 4));
            Assert.Equal(other_pawn.Position, (0, 3));
        }

        [Fact]
        public void WhitePawn_CanTakePiece()
        {
            MoveResult result;
            GameError error;
            ChessPiece? mysteryPiece;
            BaseChessBoard board = new BaseChessBoard(2, 3);
            var pawn = new Pawn(board, TeamColor.White, (0, 0));
            new Pawn(board, TeamColor.Black, (1, 1));
            new Pawn(board, TeamColor.Black, (0, 2));

            Assert.True(
                pawn.TryRegularMove(
                    moveDelta: (1, 1),
                    out result),
                result.Message);
            Assert.Equal((1, 1), pawn.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: pawn.Position,
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(pawn, mysteryPiece);

            Assert.True(
                pawn.TryRegularMove(
                    moveDelta: (-1, 1),
                    out result),
                result.Message);
            Assert.Equal((0, 2), pawn.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: pawn.Position,
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(pawn, mysteryPiece);
        }

        [Fact]
        public void BlackPawn_CanTakePiece()
        {
            MoveResult result;
            GameError error;
            ChessPiece? mysteryPiece;
            BaseChessBoard board = new BaseChessBoard(2, 3);
            var pawn = new Pawn(board, TeamColor.Black, (0, 2));
            new Pawn(board, TeamColor.White, (1, 1));
            new Pawn(board, TeamColor.White, (0, 0));

            Assert.True(
                pawn.TryRegularMove(
                    moveDelta: (1, -1),
                    out result),
                result.Message);
            Assert.Equal((1, 1), pawn.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: pawn.Position,
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error)); 
            Assert.Equal(pawn, mysteryPiece);

            Assert.True(
                pawn.TryRegularMove(
                    moveDelta: (-1, -1),
                    out result),
                result.Message);
            Assert.Equal((0, 0), pawn.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: pawn.Position,
                    piece: out mysteryPiece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(pawn, mysteryPiece);
        }

        [Fact]
        public void WhitePawn_CannotTakeOwnPiece()
        {
            MoveResult result;
            GameError error;
            BaseChessBoard board = new BaseChessBoard(2, 2);
            var pawn = new Pawn(board, TeamColor.White, (0, 0));
            var other_pawn = new Pawn(board, TeamColor.White, (1, 1));

            Assert.False(
                pawn.TryRegularMove(
                    moveDelta: (1, 1),
                    out result),
                result.Message);
            Assert.Equal((0, 0), pawn.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (1,1),
                    piece: out ChessPiece? mystery_piece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(other_pawn, mystery_piece);
        }

        [Fact]
        public void BlackPawn_CannotTakeOwnPiece()
        {
            MoveResult result;
            GameError error;
            BaseChessBoard board = new BaseChessBoard(2, 2);
            var pawn = new Pawn(board, TeamColor.Black, (0, 1));
            var other_pawn = new Pawn(board, TeamColor.Black, (1, 0));

            Assert.False(
                pawn.TryRegularMove(
                    moveDelta: (1, -1),
                    out result
                ), 
            result.Message);
            Assert.Equal((0, 1), pawn.Position);
            Assert.True(
                board.TryGetPieceAtPosition(
                    position: (1, 0),
                    piece: out ChessPiece? mystery_piece,
                    error: out error),
                GameErrorExtensions.ToString(error));
            Assert.Equal(other_pawn, mystery_piece);
        }

        // ========================================
        // Getting all legal moves
        // ========================================

        public static TheoryData<Position, Position[], Position[]> WhitePawnCases => new()
        {
            {(0,1), [(1,2)], [(0,2), (0,3), (1,2)] },
            {(0,2), [(1,3)], [(0,3), (1,3)] },
            {(7,1), [(7,3), (6,2)], [(7,2), (6,2)] },
            {(4,7), [], [] },
            {(4,1), [(5,1)], [(4,2), (4,3)] }
        };

        [Theory]
        [MemberData(nameof(WhitePawnCases))]
        public void WhitePawn_GetsAllLegalMoves(Position startPos, Position[] enemyPiecePositions, Position[] ExpectedMoveToPositions)
        {
            BaseChessBoard board = new BaseChessBoard(8, 8);
            Pawn pawn = new Pawn(board, TeamColor.White, startPos);

            foreach (Position pos in enemyPiecePositions) 
                _ = new Pawn(board, TeamColor.Black, pos);

            Assert.Equivalent(ExpectedMoveToPositions, pawn.GetLegalMoves());
        }

        public static TheoryData<Position, Position[], Position[]> BlackPawnCases => new()
        {
            {(0,7), [(1,6)], [(0,6), (0,5), (1,6)] },
            {(0,6), [(1,5)], [(0,5), (1,5)] },
            {(7,7), [(7,5), (6,6)], [(7,6), (6,6)] },
            {(4,0), [], [] },
            {(4,7), [(5,7)], [(4,6), (4,5)] }
        };

        [Theory]
        [MemberData(nameof(BlackPawnCases))]
        public void BlackPawn_GetsAllLegalMoves(Position startPos, Position[] enemyPiecePositions, Position[] ExpectedMoveToPositions)
        {
            BaseChessBoard board = new BaseChessBoard(8, 8);
            Pawn pawn = new Pawn(board, TeamColor.Black, startPos);

            foreach (Position pos in enemyPiecePositions)
                _ = new Pawn(board, TeamColor.White, pos);

            Assert.Equivalent(ExpectedMoveToPositions, pawn.GetLegalMoves());
        }
    }
}
