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
        private readonly MoveDelta[] _directions;

        public SimpleSteppingMoveSet(MoveDelta[] directions)
        {
            ArgumentNullException.ThrowIfNull(directions);
            Debug.Assert(directions.Length > 0, "At least one direction is required.");

            _directions = (MoveDelta[])directions.Clone();
        }

        public List<Position> GetLegalMoves(
            Piece piece,
            Position pos,
            ChessBoard board)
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
                    position: targetPosition,
                    out Piece? otherPiece,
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

        public bool IsLegalMove(
            Piece piece,
            MoveDelta moveDelta,
            ChessBoard board,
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

            if (board.TryGetPieceAtPositionUnchecked(
                targetPos,
                out Piece? otherPiece,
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
            Piece piece,
            Move move,
            ChessBoard board,
            out GameError error)
            => IsLegalMove(
                piece,
                move.ToDelta(),
                board,
                out error);
    }
}
