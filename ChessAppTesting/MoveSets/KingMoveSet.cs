using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.Pieces;
using ChessAppTesting.Records;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Swift;
using System.Text;

namespace ChessAppTesting.MoveSets
{
    internal class KingMoveSet : IMoveSet
    {

        // ==========================================
        // == Static Properties =====================
        // ==========================================

        private static readonly MoveDelta[] stepMoves = [(0,1), (1,1), (1,0), (1,-1), (0, -1), (-1, -1), (-1, 0), (-1, 1)];
        private static readonly MoveDelta[] castleMoves = [(-2, 0), (2, 0)];
        private static readonly MoveDelta[] allMoves = [.. stepMoves, ..castleMoves];

        // ==========================================
        // == IMoveSet methods ======================
        // ==========================================
        public IEnumerable<Position> GetLegalAttacks(
            IPiece piece,
            Position pos,
            IBoardView board)
            => GetLegalMoves(piece, pos, board);

        public IEnumerable<Position> GetLegalMoves(
            IPiece piece, 
            Position pos,
            IBoardView board)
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

        public bool IsLegalMove(
            IPiece piece, 
            MoveDelta moveDelta, 
            IBoardView board, 
            out GameError error)
            => IsLegalMove(piece, (piece.Position, piece.Position + moveDelta), moveDelta, board, out error);

        public bool IsLegalMove(
            IPiece piece, 
            Move move,
            IBoardView board, 
            out GameError error)
            => IsLegalMove(piece, move, move.ToDelta(), board, out error);

        public bool IsLegalAttack(
            IPiece piece, 
            MoveDelta moveDelta,
            IBoardView board, 
            out GameError error)
            => IsLegalMove(piece, moveDelta, board, out error);

        public bool IsLegalAttack(
            IPiece piece, 
            Move move,
            IBoardView board, 
            out GameError error)
            => IsLegalMove(piece, move, board, out error);

        public IEnumerable<Position> GetSquaresAttacking(
            Position targetPos,
            IBoardView board)
        {
            return [.. stepMoves
                        .Select(moveDelta => targetPos + moveDelta)
                        .Where(board.PositionInBoard)];
        }

        // ==========================================
        // == Helper methods ========================
        // ==========================================
        private bool IsLegalMove(
            IPiece king, 
            Move move, 
            MoveDelta moveDelta, 
            IBoardView board, 
            out GameError error)
        {

            if (stepMoves.Contains(moveDelta))
                return CanKingMoveOnto(king, move, board, out error);
            
            if (castleMoves.Contains(moveDelta))
            {
                if (!board.HasCastlingRights(king.Color))
                {
                    error = GameError.MoveConditionsNotMet;
                    return false;
                }
                if(!TryGetMovedOverSquare(king, moveDelta, out Position? movedOverPos))
                {
                    error = GameError.MovePathBlocked;
                    return false;
                }
                if (!CanKingMoveOnto(king, (king.Position, movedOverPos.Value), board, out error)
                   || !CanKingMoveOnto(king, move, board, out error))
                    return false;
                if (!IsRookAvailable(king, moveDelta, board, out _))
                {
                    error = GameError.MoveConditionsNotMet;
                    return false;
                }
                return true;
            }
            error = GameError.None;
            return false;
        }

        public static bool IsRookAvailable(
            IPiece king,
            MoveDelta castleMove,
            IBoardView board,
            [NotNullWhen(true)] out IPiece? rook)
        {
            IEnumerable<IPiece> castlingRooks = board.GetCastleRooks(king.Color); 

            foreach (IPiece potentialRook in castlingRooks)
                if (potentialRook.GetDelta(king).Direction() == castleMove.Direction())
                {
                    rook = potentialRook;
                    return true;
                }
            rook = null;
            return false;
        }

        private bool CanKingMoveOnto(
            IPiece king, 
            Move move, 
            IBoardView board, 
            out GameError error)
        {

            if (!board.PositionInBoard(move.To))
            {
                error = GameError.MoveOutOfBounds;
                return false;
            }

            // Not blocked
            if (board.TryGetPieceAtPosition(move.To, out IPiece? otherPiece, out error)
                && king.Color == otherPiece.Color)
            {
                error = GameError.CannotTakeOwnPiece;
                return false;
            }

            // Not hit by enemy
            if (board.IsSquareAttacked(move.To, king.Color.GetOpp()))
            {
                error = GameError.MoveLeavesKingInCheck;
                return false;
            }

            return true;
        }

        public static bool TryGetMovedOverSquare(
            IPiece king, 
            MoveDelta moveDelta, 
            [NotNullWhen(true)] out Position? movedOverPos)
        {
            switch (moveDelta)
            {
                case (-2, 0): // Queenside castle
                    movedOverPos = king.Position + (-1, 0);
                    return true;
                case (2, 0): // Kingside castle
                    movedOverPos = king.Position + (1, 0);
                    return true;
                default:
                    movedOverPos = null;
                    return false;
            }
        }

        public static MoveDelta[] GetCastleMoves()
            => castleMoves;
    }
}
