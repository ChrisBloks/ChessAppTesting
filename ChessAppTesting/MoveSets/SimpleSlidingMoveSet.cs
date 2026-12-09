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
        private readonly MoveDelta[] _directions;

        public SimpleSlidingMoveSet(MoveDelta[] directions)
        {
            ArgumentNullException.ThrowIfNull(directions);
            Debug.Assert(directions.Length > 0, "At least one direction is required.");
            Debug.Assert(directions.All(d => d.IsUnitStep),
                "SimpleSlidingMoveSet requires all directions to be unit steps.");

            _directions = (MoveDelta[])directions.Clone();
        }

        public List<Position> GetLegalAttacks(
            ChessPiece piece, 
            Position pos, 
            BaseChessBoard board)
        {
            List<Position> legalMoves = [];
            int maxDist = Math.Max(board.width, board.height);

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

        public List<Position> GetLegalMoves(
            ChessPiece piece,
            Position startPos,
            BaseChessBoard board)
        {
            List<Position> legalMoves = [];
            int maxDist = Math.Max(board.width, board.height);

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
            }
            return legalMoves;
        }

        public bool IsLegalAttack(ChessPiece piece, MoveDelta moveDelta, BaseChessBoard board, out GameError error)
            => IsLegalAttack(piece, (piece.Position, piece.Position + moveDelta), moveDelta, board, out error);


        public bool IsLegalAttack(ChessPiece piece, Move move, BaseChessBoard board, out GameError error)
            => IsLegalAttack(piece, move, move.ToDelta(), board, out error);

        private bool IsLegalAttack(ChessPiece piece, Move move, MoveDelta moveDelta, BaseChessBoard board, out GameError error)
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
                if (!board.IsValidEmptyPosition(tempPos))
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

        public bool IsLegalMove(
            ChessPiece piece, 
            MoveDelta moveDelta, 
            BaseChessBoard board, 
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
                if (!board.IsValidEmptyPosition(tempPos))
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
                piece, move.ToDelta(), board, out error);
    }
}
