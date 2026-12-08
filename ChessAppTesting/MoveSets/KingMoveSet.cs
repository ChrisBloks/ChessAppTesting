using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.Pieces;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace ChessAppTesting.MoveSets
{
    internal class KingMoveSet : IMoveSet
    {
        private static readonly MoveDelta[] stepMoves = [(0,1), (1,1), (1,0), (1,-1), (0, -1), (-1, -1), (-1, 0), (-1, 1)];
        private static readonly MoveDelta[] castleMoves = [(-2, 0), (2, 0)];
        private static readonly MoveDelta[] allMoves = [.. stepMoves, ..castleMoves];

        public List<Position> GetLegalAttacks(Piece piece, Position pos, BaseChessBoard board)
            => GetLegalMoves(piece, pos, board);

        public List<Position> GetLegalMoves(Piece piece, Position pos, BaseChessBoard board)
        {
            Position startPos = piece.Position;
            return [.. allMoves
                    .Select(moveDelta => (new Move(startPos, startPos + moveDelta), moveDelta))
                    .Where(move => IsLegalMove(piece,
                                               move.Item1,
                                               move.moveDelta,
                                               board,
                                               out _))
                    .Select(move => move.Item1.To)];
        }

        public bool IsLegalAttack(Piece piece, MoveDelta moveDelta, BaseChessBoard board, out GameError error)
            => IsLegalMove(piece, moveDelta, board, out error);

        public bool IsLegalAttack(Piece piece, Move move, BaseChessBoard board, out GameError error)
            => IsLegalMove(piece, move, board, out error);

        public bool IsLegalMove(Piece piece, MoveDelta moveDelta, BaseChessBoard board, out GameError error)
            => IsLegalMove(piece, (piece. Position, piece.Position + moveDelta), moveDelta, board, out error);

        public bool IsLegalMove(Piece piece, Move move, BaseChessBoard board, out GameError error)
            => IsLegalMove(piece, move, move.ToDelta(), board, out error);
        private bool IsLegalMove(Piece piece, Move move, MoveDelta moveDelta, BaseChessBoard board, out GameError error)
        {
            bool CanKingMoveOnto(Position pos, out GameError error)
            {

                if (!board.PositionInBoard(pos))
                {
                    error = GameError.MoveOutOfBounds;
                    return false;
                }

                // Not blocked
                if (board.TryGetPieceAtPosition(move.To, out Piece? otherPiece, out error)
                    && piece.Color == otherPiece.Color)
                {
                    error = GameError.CannotTakeOwnPiece;
                    return false;
                }

                // Not hit by enemy
                if (board.IsSquareAttacked(move.To, TeamColor.Black))
                {
                    error = GameError.MoveLeavesKingInCheck;
                    return false;
                }

                return true;
            }

            bool TryGetMovedOverSquare(MoveDelta moveDelta, [NotNullWhen(true)] out Position? movedOverPos)
            {
                switch (moveDelta)
                {
                    case (-2, 0): // Queenside castle
                        movedOverPos = piece.Position + (-1, 0);
                        return true;
                    case (2, 0): // Kingside castle
                        movedOverPos = piece.Position + (1, 0);
                        return true;
                    default:
                        movedOverPos = null;
                        return false;
                            
                }
            }

            bool IsRookAvailable(MoveDelta moveDelta)
            {
                // Keep sliding in direction until a piece is hit
                int maxDist = Math.Max(board.width, board.height);
                Position startPos = piece.Position;
                MoveDelta dir = moveDelta.Direction();
                for(int dist = 1; dist < maxDist; dist++)
                {
                    Position targetPosition = startPos + dir * dist;

                    if (!board.PositionInBoard(targetPosition))
                        return false;
                    
                    if (board.TryGetPieceAtPosition(targetPosition, out Piece? otherPiece, out _))
                    {
                        if (otherPiece.Color != piece.Color)
                            return false;
                        

                        if (otherPiece.Type != PieceType.Rook)
                            return false;

                        if (otherPiece.hasMoved)
                            return false;

                        return true;
                    }
                }
                return false;

            }

            if (stepMoves.Contains(moveDelta))
                return CanKingMoveOnto(move.To, out error);
            
            if (castleMoves.Contains(moveDelta))
            {
                if (!board.HasCastlingRights(piece.Color))
                {
                    error = GameError.MoveConditionsNotMet;
                    return false;
                }
                if(!TryGetMovedOverSquare(moveDelta, out Position? movedOverPos))
                {
                    error = GameError.MovePathBlocked;
                    return false;
                }
                if (!CanKingMoveOnto(movedOverPos.Value, out error)
                   || !CanKingMoveOnto(move.To, out error))
                    return false;
                if (!IsRookAvailable(moveDelta))
                {
                    error = GameError.MoveConditionsNotMet;
                    return false;
                }
                return true;
            }
            error = GameError.None;
            return false;
        }


    }
}
