using ChessAppTesting.Enums;
using ChessAppTesting.Structs;
using ChessAppTesting.Pieces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using ChessAppTesting.ChessBoards;

namespace ChessAppTesting.MoveSets
{
    [method: SetsRequiredMembers]
    internal class PawnMoveSet(TeamColor color) : IMoveSet
    {
        internal required List<MoveDelta> CandidateMoves = color switch
        {
            TeamColor.White => [(0, 1), (0, 2), (-1, 1), (1, 1)],
            TeamColor.Black => [(0, -1), (0, -2), (-1, -1), (1, -1)],
            _ => [],
        };

        public List<Position> GetLegalMoves(
            ChessPiece piece,
            Position pos,
            BaseChessBoard board)
        {
            return [.. CandidateMoves
                .Where(
                    moveDelta => IsLegalMove(
                        piece: piece,
                        moveDelta: moveDelta,
                        board: board,
                        out _)
                    )
                .Select(
                    moveDelta => piece.Position + moveDelta
                    )
                ];

        }

        public bool IsLegalMove(ChessPiece piece, Move move, BaseChessBoard board, out GameError error)
            => IsLegalMove(piece, move.ToDelta(), board, out error);

        public bool IsLegalMove(
            ChessPiece piece,
            MoveDelta moveDelta,
            BaseChessBoard board,
            out GameError error)
        {
            if (!MoveInCorrectDirection(piece, moveDelta))
            {
                error = GameError.InvalidMoveForThisPiece;
                return false;
            }

            // Check if the move is legal based on the type of move
            bool legal = moveDelta switch
            {
                // Move forward one square
                (0, 1 or -1) =>
                    CheckAdvanceOne(piece, moveDelta, board, out error),
                // Move forward two squares from starting position
                (0, 2 or -2) =>
                    CheckAdvanceTwo(piece, moveDelta, board, out error),
                // Diagonal capture to the right
                (1 or -1, 1 or -1) =>
                    CheckRegularTake(piece, moveDelta, board, out error),
                // Diagonal capture to the left
                _ => HandleDefault(out error)
            };
            return legal;
        }

        private static bool MoveInCorrectDirection(
            ChessPiece pawn,
            MoveDelta moveDelta)
        {
            int moveDir = pawn.Color == TeamColor.White ? 1 : -1;
            return moveDir == Math.Sign(moveDelta.Dy);
        }

        private static bool CheckAdvanceOne(
            ChessPiece pawn,
            MoveDelta moveDelta,
            BaseChessBoard board,
            out GameError error)
        {
            if (board.IsPositionOccupied(position: pawn.Position + moveDelta))
            {
                error = GameError.MoveBlockedByPiece;
                return false;
            }
            error = GameError.None;
            return true;
        }

        private static bool CheckAdvanceTwo(
            ChessPiece pawn,
            MoveDelta moveDelta,
            BaseChessBoard board,
            out GameError error)
        {
            Position moveFrom = pawn.Position;

            if (!IsOnStartRanks(pawn, moveFrom, board))
            {
                error = GameError.MoveConditionsNotMet;
                return false;
            }

            if (board.IsPositionOccupied(moveFrom + moveDelta.Direction())
                || board.IsPositionOccupied(position: moveFrom + moveDelta))
            {
                error = GameError.MoveBlockedByPiece;
                return false;
            }

            error = GameError.None;
            return true;
        }

        private static bool CheckRegularTake(
            ChessPiece pawn,
            MoveDelta moveDelta,
            BaseChessBoard board,
            out GameError error)
        {
            if (!board.TryGetPieceAtPosition(pawn.Position + moveDelta, out ChessPiece? mysteryPiece, out _))
            {
                error = GameError.MoveConditionsNotMet;
                return false;
            }

            if (pawn.Color == mysteryPiece.Color)
            {
                error = GameError.CannotTakeOwnPiece;
                return false;
            }

            error = GameError.None;
            return true;
        }

        private static bool IsOnStartRanks(ChessPiece pawn, Position position, BaseChessBoard board)
        {
            return pawn.Color switch
            {
                TeamColor.White =>
                    position.Y == 1 ||
                    position.Y == 0,
                TeamColor.Black =>
                    position.Y == (board.height - 1) ||
                    position.Y == (board.height - 2),
                _ => false
            };
        }

        private static bool HandleDefault(out GameError error)
        {
            error = GameError.InvalidMoveForThisPiece;
            return false;
        }

        public List<Position> GetLegalAttacks(ChessPiece piece, Position pos, BaseChessBoard board)
        {
            MoveDelta[] attacks = piece.Color switch
            {
                TeamColor.White => [(-1, 1), (1, 1)],
                TeamColor.Black => [(-1, -1), (1, -1)],
                _ => [],
            };

            return [.. attacks
                        .Select(moveDelta => (new Move(piece.Position, piece.Position + moveDelta), moveDelta))
                        .Where(moveDelta => IsLegalAttack(piece, moveDelta.Item1, moveDelta.Item2, board, out _))
                        .Select(move => move.Item1.To)];
        }

        public bool IsLegalAttack(ChessPiece piece, MoveDelta moveDelta, BaseChessBoard board, out GameError error)
            => IsLegalAttack(piece, (piece.Position, piece.Position + moveDelta), moveDelta, board, out error);

        public bool IsLegalAttack(ChessPiece piece, Move move, BaseChessBoard board, out GameError error)
            => IsLegalAttack(piece, move, move.ToDelta(), board, out error);


        private bool IsLegalAttack(ChessPiece piece, Move move, MoveDelta moveDelta, BaseChessBoard board, out GameError error)
        {
            if (!board.PositionInBoard(move.To))
            {
                error = GameError.MoveOutOfBounds;
                return false;
            }

            bool legal;
            switch (piece.Color)
            {
                case TeamColor.White:
                    legal = (moveDelta == (-1, 1) || moveDelta == (1, 1));
                    error = GameError.None;
                    return legal;
                case TeamColor.Black:
                    legal = (moveDelta == (-1, -1) || moveDelta == (1, -1));
                    error = GameError.None;
                    return legal;
                default:
                    error = GameError.InvalidMoveForThisPiece;
                    return false;
            }
        }
    }
}
