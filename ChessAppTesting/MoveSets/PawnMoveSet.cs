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
    internal class PawnMoveSet : IMoveSet
    {
        // ==========================================
        // == Properties ============================
        // ==========================================
        internal readonly MoveDelta[] WalkingMoves;
        internal readonly MoveDelta[] AttackingMoves;
        internal readonly MoveDelta[] AllMoves;

        // ==========================================
        // == Constructors ==========================
        // ==========================================
        public PawnMoveSet(TeamColor color)
        {
            switch (color)
            {
                case TeamColor.White:
                    WalkingMoves = [(0, 1), (0, 2)];
                    AttackingMoves = [(-1, 1), (1, 1)];
                    AllMoves = [.. WalkingMoves, .. AttackingMoves];
                    break;
                case TeamColor.Black:
                    WalkingMoves = [(0, -1), (0, -2)];
                    AttackingMoves = [(-1, -1), (1, -1)];
                    AllMoves = [.. WalkingMoves, .. AttackingMoves];
                    break;
                default:
                    throw new InvalidDataException($"Color {color} is not a valid TeamColor for PawnMoveSet!");
            }
        }

        // ==========================================
        // == Game Logic ============================
        // ==========================================
        public IEnumerable<Position> GetLegalMoves(
            ChessPiece piece,
            Position pos,
            IBoardView board)
        {
            return [.. AllMoves
                .Where(
                    moveDelta => IsLegalMove(
                        startingPos: pos,
                        moveDelta: moveDelta,
                        ownColor: piece.Color,
                        board: board,
                        error: out _)
                    )
                .Select(
                    moveDelta => pos + moveDelta
                    )
                ];
        }

        public IEnumerable<Position> GetLegalAttacks(
            ChessPiece piece,
            Position pos,
            IBoardView board)
        {
            return [.. AttackingMoves
                .Where(
                    moveDelta => IsLegalAttack(
                        startingPos: pos,
                        moveDelta: moveDelta,
                        ownColor: piece.Color,
                        board: board,
                        out _)
                    )
                .Select(
                    moveDelta => piece.Position + moveDelta
                    )
                ];
        }

        public bool IsLegalMove(ChessPiece piece, Move move, IBoardView board, out GameError error)
            => IsLegalMove(piece.Position, move.ToDelta(), piece.Color, board, out error);
        public bool IsLegalMove(ChessPiece piece, MoveDelta moveDelta, IBoardView board, out GameError error)
            => IsLegalMove(piece.Position, moveDelta, piece.Color, board, out error);
        public bool IsLegalMove(
            Position startingPos,
            MoveDelta moveDelta,
            TeamColor ownColor,
            IBoardView board,
            out GameError error)
        {
            if (!MoveInCorrectDirection(moveDelta, ownColor))
            {
                error = GameError.InvalidMoveForThisPiece;
                return false;
            }

            // Check if the move is legal based on the type of move
            bool legal = moveDelta switch
            {
                // Move forward one square
                (0, 1 or -1) =>
                    CheckAdvanceOne(startingPos, moveDelta, board, out error),
                // Move forward two squares from starting position
                (0, 2 or -2) =>
                    CheckAdvanceTwo(startingPos, moveDelta, ownColor, board, out error),
                // Diagonal capture to the right
                (1 or -1, 1 or -1) =>
                    CheckRegularTake(startingPos, moveDelta, ownColor, board, out error),
                // Diagonal capture to the left
                _ => HandleDefault(out error)
            };
            return legal;
        }

        public bool IsLegalAttack(ChessPiece piece, MoveDelta moveDelta, IBoardView board, out GameError error)
            => IsLegalAttack(piece.Position, moveDelta, piece.Color, board, out error);

        public bool IsLegalAttack(ChessPiece piece, Move move, IBoardView board, out GameError error)
            => IsLegalAttack(piece.Position, move.ToDelta(), piece.Color, board, out error);

        private bool IsLegalAttack(
            Position startingPos,
            MoveDelta moveDelta,
            TeamColor ownColor,
            IBoardView board,
            out GameError error)
        {
            if (!MoveInCorrectDirection(moveDelta, ownColor))
            {
                error = GameError.InvalidMoveForThisPiece;
                return false;
            }

            if (moveDelta != (-1, 1) || moveDelta != (1, 1)
                || moveDelta != (-1, -1) || moveDelta != (1, -1))
            {
                error = GameError.InvalidMoveForThisPiece;
                return false;
            }

            return CheckRegularTake(startingPos, moveDelta, ownColor, board, out error);
        }

        public IEnumerable<Position> GetSquaresAttacking(
            Position targetPos,
            IBoardView board)
        {
            foreach(MoveDelta moveDelta in AttackingMoves.Select(m => m.FlipHorizontally()))
            {
                Position attackingPos = targetPos + moveDelta;
                if (board.PositionInBoard(attackingPos))
                    yield return attackingPos;
            }
        }

        // ==========================================
        // == Extra game logic ======================
        // ==========================================
        private static bool CheckAdvanceOne(
            Position startingPos,
            MoveDelta moveDelta,
            IBoardView board,
            out GameError error)
        {
            if (board.IsPositionOccupied(startingPos + moveDelta))
            {
                error = GameError.MoveBlockedByPiece;
                return false;
            }
            error = GameError.None;
            return true;
        }

        private static bool CheckAdvanceTwo(
            Position startingPos,
            MoveDelta moveDelta,
            TeamColor ownColor,
            IBoardView board,
            out GameError error)
        {

            if (!IsOnStartRanks(startingPos, ownColor, board))
            {
                error = GameError.MoveConditionsNotMet;
                return false;
            }

            if (board.IsPositionOccupied(startingPos + moveDelta.Direction())
                || board.IsPositionOccupied(startingPos + moveDelta))
            {
                error = GameError.MoveBlockedByPiece;
                return false;
            }

            error = GameError.None;
            return true;
        }

        private static bool CheckRegularTake(
            Position startingPos,
            MoveDelta moveDelta,
            TeamColor ownColor,
            IBoardView board,
            out GameError error)
        {
            if (!board.TryGetPieceAtPosition(
                startingPos + moveDelta,
                out IPiece? mysteryPiece))
            {
                error = GameError.MoveConditionsNotMet;
                return false;
            }

            if (ownColor == mysteryPiece.GetColor())
            {
                error = GameError.CannotTakeOwnPiece;
                return false;
            }

            error = GameError.None;
            return true;
        }

        private static bool MoveInCorrectDirection(
            MoveDelta moveDelta,
            TeamColor color)
        {
            int moveDir = color == TeamColor.White ? 1 : -1;
            return moveDir == Math.Sign(moveDelta.Dy);
        }

        private static bool IsOnStartRanks(
            Position position,
            TeamColor ownColor,
            IBoardView board)
        {
            return ownColor switch
            {
                TeamColor.White =>
                    position.Y == 1 ||
                    position.Y == 0,
                TeamColor.Black =>
                    position.Y == (board.GetHeight() - 1) ||
                    position.Y == (board.GetWidth() - 2),
                _ => false
            };
        }

        private static bool HandleDefault(
            out GameError error)
        {
            error = GameError.InvalidMoveForThisPiece;
            return false;
        }
    }
}
