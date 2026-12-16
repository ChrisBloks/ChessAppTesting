using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.Pieces;
using ChessAppTesting.Structs;
using ChessAppTesting.Tools;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ChessAppTesting.MoveSets
{
    internal class SimpleSlidingMoveSet : IMoveSet
    {
        // ==========================================
        // == Static Properties =====================
        // ==========================================
        private readonly MoveDelta[] _directions;

        // ==========================================
        // == Constructors ==========================
        // ==========================================
        public SimpleSlidingMoveSet(MoveDelta[] directions)
        {
            ArgumentNullException.ThrowIfNull(directions);
            Debug.Assert(directions.Length > 0, "At least one direction is required.");
            Debug.Assert(directions.All(d => d.IsUnitStep),
                "SimpleSlidingMoveSet requires all directions to be unit steps.");

            _directions = (MoveDelta[])directions.Clone();
        }

        // ==========================================
        // == IMoveSet methods ======================
        // ==========================================
        public IEnumerable<Position> GetLegalMoves(
            IPiece piece,
            Position startPos,
            IBoardView board)
        {
            List<Position> legalMoves = [];
            int maxDist = Math.Max(board.Width, board.Height);

            foreach (MoveDelta dir in _directions)
            {
                for (int dist = 1; dist < maxDist; dist++)
                {
                    Position targetPosition = startPos + dir * dist;

                    if (!board.PositionInBoard(targetPosition))
                    {
                        break;
                    }

                    if (board.TryGetPieceAtPosition(
                        targetPosition,
                        out IPiece? otherPiece,
                        out _))
                    {
                        // Cannot take own pieces
                        if (otherPiece.Color != piece.Color)
                        {
                            legalMoves.Add(targetPosition);
                        }
                        break;
                    }
                    legalMoves.Add(targetPosition);
                }
            }
            return legalMoves;
        }

        public List<Position> GetLegalAttacks(
            IPiece piece, 
            Position pos, 
            IBoardView board)
        {
            List<Position> legalMoves = [];
            int maxDist = Math.Max(board.Width, board.Height);

            foreach (MoveDelta dir in _directions)
            {
                for (int dist = 1; dist < maxDist; dist++)
                {
                    Position targetPosition = pos + dir * dist;

                    if (!board.PositionInBoard(targetPosition))
                    {
                        break;
                    }

                    if (board.IsPositionOccupied(targetPosition))
                    {
                        legalMoves.Add(targetPosition);
                        break;
                    }
                    legalMoves.Add(targetPosition);
                }
            }
            return legalMoves;
        }

        public bool IsLegalMove(
            IPiece piece,
            MoveDelta moveDelta,
            IBoardView board,
            out GameError error)
        {
            // ASSUMPTION: This is a simple sliding moveset which moves over directly adjacent squares (no squares are 'jumped' over)
            MoveDelta direction = moveDelta.Normalized();
            if (!_directions.Contains(direction))
            {
                error = GameError.InvalidMoveForThisPiece;
                return false;
            }

            Position startPos = piece.Position;
            int maxDist = moveDelta.StepCount;
            for (int dist = 1; dist < maxDist; dist++)
            {
                Position tempPos = startPos + direction * dist;
                if (board.IsPositionOccupied(tempPos))
                {
                    error = GameError.MovePathBlocked;
                    return false;
                }
            }

            Position targetPosition = startPos + moveDelta;

            if (!board.PositionInBoard(targetPosition))
            {
                error = GameError.MoveOutOfBounds;
                return false;
            }

            if (board.TryGetPieceAtPosition(
                targetPosition,
                out IPiece? otherPiece,
                out _)
                && piece.Color == otherPiece.Color)
            {
                error = GameError.CannotTakeOwnPiece;
                return false;
            }

            error = GameError.None;
            return true;
        }

        public bool IsLegalMove(
            IPiece piece,
            Move move,
            IBoardView board,
            out GameError error)
        => IsLegalMove(
            piece, move.ToDelta(), board, out error);

        public bool IsLegalAttack(IPiece piece, MoveDelta moveDelta, IBoardView board, out GameError error)
            => IsLegalAttack(piece, (piece.Position, piece.Position + moveDelta), moveDelta, board, out error);

        public bool IsLegalAttack(IPiece piece, Move move, IBoardView board, out GameError error)
            => IsLegalAttack(piece, move, move.ToDelta(), board, out error);

        private bool IsLegalAttack(IPiece piece, Move move, MoveDelta moveDelta, IBoardView board, out GameError error)
        {
            // ASSUMPTION: This is a simple sliding moveset which moves over directly adjacent squares (no squares are 'jumped' over)
            MoveDelta direction = moveDelta.Normalized();
            if (!_directions.Contains(direction))
            {
                error = GameError.InvalidMoveForThisPiece;
                return false;
            }

            Position startPos = piece.Position;
            int maxDist = moveDelta.StepCount;
            for (int dist = 1; dist < maxDist; dist++)
            {
                Position tempPos = startPos + direction * dist;
                if (board.IsPositionOccupied(tempPos))
                {
                    error = GameError.MovePathBlocked;
                    return false;
                }
            }

            Position targetPosition = startPos + moveDelta;

            if (!board.PositionInBoard(targetPosition))
            {
                error = GameError.MoveOutOfBounds;
                return false;
            }

            error = GameError.None;
            return true;
        }

        IEnumerable<Position> IMoveSet.GetLegalAttacks(IPiece piece, Position pos, IBoardView board)
        {
            return GetLegalAttacks(piece, pos, board);
        }

        public IEnumerable<Position> GetSquaresAttacking(Position targetPos, IBoardView board)
        {
            List<Position> legalMoves = [];
            // Search should terminate on finding the board edge
            // In case detecting board edge fails, set a max iteration
            int maxDist = Math.Max(board.Width, board.Height);

            foreach (MoveDelta dir in _directions)
            {
                for (int dist = 1; dist < maxDist; dist++)
                {
                    Position targetPosition = targetPos + dir * dist;

                    if (!board.PositionInBoard(targetPosition))
                    {
                        break;
                    }

                    if (board.TryGetPieceAtPosition(
                        targetPosition,
                        out IPiece? otherPiece,
                        out _))
                    {
                        legalMoves.Add(targetPosition);
                        break;
                    }
                    legalMoves.Add(targetPosition);
                }
            }
            return legalMoves;
        }
    }
}
