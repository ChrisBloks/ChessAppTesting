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
    internal class SimpleSteppingMoveSet : IMoveSet
    {
        // ==========================================
        // == Properties ============================
        // ==========================================
        private readonly MoveDelta[] _directions;

        // ==========================================
        // == Constructors ==========================
        // ==========================================
        public SimpleSteppingMoveSet(MoveDelta[] directions)
        {
            ArgumentNullException.ThrowIfNull(directions);
            Debug.Assert(directions.Length > 0, "At least one direction is required.");

            _directions = (MoveDelta[])directions.Clone();
        }

        // ==========================================
        // == IMoveSet methods ======================
        // ==========================================
        public IEnumerable<Position> GetLegalMoves(
            IPiece piece,
            Position pos,
            IBoardView board)
        {
            List<Position> legalMoves = [];
            Position startPos = piece.Position;
            foreach (MoveDelta dir in _directions)
            {
                Position targetPosition = startPos + dir;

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

            return legalMoves;
        }

        public IEnumerable<Position> GetLegalAttacks(
            IPiece piece, 
            Position pos, 
            IBoardView board)
        {
            List<Position> legalMoves = [];
            Position startPos = piece.Position;
            foreach (MoveDelta dir in _directions)
            {
                Position targetPosition = startPos + dir;

                if (!board.PositionInBoard(targetPosition))
                    break;

                if (board.IsPositionOccupied(targetPosition))
                {
                    legalMoves.Add(targetPosition);
                    break;
                }
                legalMoves.Add(targetPosition);
            }
            return legalMoves;
        }

        public bool IsLegalMove(
            IPiece piece,
            MoveDelta moveDelta,
            IBoardView board,
            out GameError error)
        {
            if (!_directions.Contains(moveDelta))
            {
                error = GameError.InvalidMoveForThisPiece;
                return false;
            }

            Position targetPos = piece.Position + moveDelta;

            if (!board.PositionInBoard(targetPos))
            {
                error = GameError.MoveOutOfBounds;
                return false;
            }

            if (board.IsPositionOccupiedUnsafe(targetPos))
            {
                IPiece otherPiece = board.GetPieceAtPositionUnsafe(targetPos);
                if (otherPiece.Color == piece.Color)
                {
                    error = GameError.CannotTakeOwnPiece;
                    return false;
                }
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
                piece,
                move.ToDelta(),
                board,
                out error);

        public bool IsLegalAttack(
            IPiece piece, 
            MoveDelta moveDelta, 
            IBoardView board, 
            out GameError error)
            => IsLegalAttack(piece, (piece.Position, piece.Position + moveDelta), moveDelta, board, out error);

        public bool IsLegalAttack(
            IPiece piece, 
            Move move, 
            IBoardView board, 
            out GameError error)
            => IsLegalAttack(piece, move, move.ToDelta(), board, out error);

        private bool IsLegalAttack(
            IPiece piece, 
            Move move, 
            MoveDelta moveDelta, 
            IBoardView board, 
            out GameError error)
        {
            if (!_directions.Contains(moveDelta))
            {
                error = GameError.InvalidMoveForThisPiece;
                return false;
            }

            if (!board.PositionInBoard(move.To))
            {
                error = GameError.MoveOutOfBounds;
                return false;
            }
            error = GameError.None;
            return true;
        }

        public IEnumerable<Position> GetSquaresAttacking(
            Position targetPos,
            IBoardView board)
        {
            foreach (MoveDelta moveDelta in _directions)
            {
                Position attackingPos = targetPos + moveDelta;
                if (board.PositionInBoard(attackingPos))
                    yield return attackingPos;
            }
        }

    }
}
