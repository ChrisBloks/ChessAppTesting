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
        private readonly MoveDelta[] _directions;

        public SimpleSteppingMoveSet(MoveDelta[] directions)
        {
            ArgumentNullException.ThrowIfNull(directions);
            Debug.Assert(directions.Length > 0, "At least one direction is required.");

            _directions = (MoveDelta[])directions.Clone();
        }

        public List<Position> GetLegalAttacks(ChessPiece piece, Position pos, BaseChessBoard board)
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

        public List<Position> GetLegalMoves(
            ChessPiece piece,
            Position pos,
            BaseChessBoard board)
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
                    out ChessPiece? otherPiece,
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

        public bool IsLegalAttack(ChessPiece piece, MoveDelta moveDelta, BaseChessBoard board, out GameError error)
            => IsLegalAttack(piece, (piece.Position, piece.Position + moveDelta), moveDelta, board, out error);

        public bool IsLegalAttack(ChessPiece piece, Move move, BaseChessBoard board, out GameError error)
            => IsLegalAttack(piece, move, move.ToDelta(), board, out error);

        private bool IsLegalAttack(ChessPiece piece, Move move, MoveDelta moveDelta, BaseChessBoard board, out GameError error)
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

        public bool IsLegalMove(
            ChessPiece piece,
            MoveDelta moveDelta,
            BaseChessBoard board,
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
                out ChessPiece? otherPiece,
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
            ChessPiece piece,
            Move move,
            BaseChessBoard board,
            out GameError error)
            => IsLegalMove(
                piece,
                move.ToDelta(),
                board,
                out error);
    }
}
