using ChessAppTesting.ChessBoards;
using ChessAppTesting.Pieces;
using ChessAppTesting.Enums;
using ChessAppTesting.Records;
using System;
using System.Collections.Generic;
using System.Text;
using ChessAppTesting.Structs;

namespace ChessAppTesting.Tests.BaseChessTests
{
    public class KingTests
    {
        // Adding King to board
        [Fact]
        public void KingCanBeAddedToBoard()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "E1");
            Assert.True(
                board.TryGetPieceAtPosition(
                    "E1",
                    out IPiece? mysteryPiece,
                    out GameError error),
                error.ToString());

            Assert.Equal(king, mysteryPiece);
        }

        // Moving King around
        [Fact]
        public void KingCanMoveAround()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "B2");
            MoveDelta[] moves =
                [(0,1), (1,1), (1, 0), (1, -1),
                (0,-1), (-1, -1), (-1, 0), (-1, 1)];
            foreach (MoveDelta move in moves)
                Assert.True(
                    king.TryMove(
                        move,
                        out MoveResult result),
                    result.ToString());
        }

        // Taking pieces with king
        [Fact]
        public void KingCanTakePieces()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "B2");
            Pawn enemyPawn = new(board, TeamColor.Black, "C2");
            Rook enemyRook = new(board, TeamColor.Black, "D3");
            Assert.True(
                king.TryMove((1, 0), out MoveResult result),
                result.ToString());
            Assert.True(
                king.TryMove((1, 1), out result),
                result.ToString());
        }

        [Fact]
        public void KingCannotTakeOwnPieces()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "B2");
            Pawn friendlyPawn = new(board, TeamColor.White, "C2");
            Rook friendlyRook = new(board, TeamColor.White, "C3");
            Assert.False(
                king.TryMove((1, 0), out MoveResult result),
                result.ToString());
            Assert.False(
                king.TryMove((1, 1), out result),
                result.ToString());
        }

        // Block check with other piece
        [Fact]
        public void CheckCanBeBlocked()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "B3");
            Pawn friendlyPawn = new(board, TeamColor.White, "C2");
            Rook enemyRook = new(board, TeamColor.Black, "D3");
            Assert.True(
                friendlyPawn.TryMove((0, 1), out MoveResult result),
                result.ToString());
        }


        // Fail trying to move into check
        [Fact]
        public void CannotMoveIntoCheck()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "B2");
            Pawn friendlyPawn = new(board, TeamColor.White, "C2");
            Rook enemyRook = new(board, TeamColor.Black, "D3");
            Assert.False(
                king.TryMove((0, 1), out MoveResult result),
                result.ToString());
        }

        // Fail moving another piece placing the king in check
        [Fact]
        public void BlockingPieceCannotBeMoved()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "B2");
            Pawn friendlyPawn = new(board, TeamColor.White, "C2");
            Rook enemyRook = new(board, TeamColor.Black, "D2");
            Assert.False(
                friendlyPawn.TryMove((0, 1), out MoveResult result),
                result.ToString());
        }


        // Fail moving another piece while king is in check
        [Fact]
        public void CheckMustBeAdressed()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "B2");
            Pawn friendlyPawn = new(board, TeamColor.White, "C3");
            Rook enemyRook = new(board, TeamColor.Black, "D2");
            Assert.False(
                friendlyPawn.TryMove((0, 1), out MoveResult result),
                result.ToString());
        }

        // Castle kingside
        [Fact]
        public void WhiteKing_CanCastleKingSide()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "E1");
            Rook friendlyRook = new(board, TeamColor.White, "H1");
            Assert.True(
                king.TryMove((2, 0), out MoveResult result),
                result.ToString());
            Assert.True(
                board.TryGetPieceAtPosition(
                    "F1",
                    out IPiece? mysteryPiece,
                    out GameError error),
                error.ToString());
            Assert.Equal(friendlyRook, mysteryPiece);
        }

        // Castle Queenside
        [Fact]
        public void WhiteKing_CanCastleQueenSide()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "E1");
            Rook friendlyRook = new(board, TeamColor.White, "A1");
            Bishop enemyBishop = new(board, TeamColor.Black, "D3");
            Assert.True(
                king.TryMove((-2, 0), out MoveResult result),
                result.ToString());
            Assert.True(
                board.TryGetPieceAtPosition(
                    "D1",
                    out IPiece? mysteryPiece,
                    out GameError error),
                error.ToString());
            Assert.Equal(friendlyRook, mysteryPiece);
        }

        // Fail castling when path under attack
        [Fact]
        public void WhiteKingFails_CastlingIfPathUnderAttack()
        {
            BaseChessBoard board = new();
            King king = new(board, TeamColor.White, "E1");
            Rook kingsideFriendlyRook = new(board, TeamColor.White, "H1");
            Rook queensideFriendlyRook = new(board, TeamColor.White, "A1");
            Rook enemyRook = new(board, TeamColor.Black, "F3");
            Bishop enemyBishop = new(board, TeamColor.Black, "A4");

            Assert.False(
                king.TryMove((2, 0), out MoveResult result),
                result.ToString());
            Assert.False(
                king.TryMove((-2, 0), out result),
                result.ToString());
        }
    }
}
