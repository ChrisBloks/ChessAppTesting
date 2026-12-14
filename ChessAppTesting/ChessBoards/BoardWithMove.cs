using ChessAppTesting.Enums;
using ChessAppTesting.MoveSets;
using ChessAppTesting.Pieces;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ChessAppTesting.ChessBoards
{
    public sealed class BoardWithMove : IBoardView
    {
        // ==========================================
        // == Properties ============================
        // ==========================================
        private readonly IBoardView inner;
        private readonly Move move;
        private readonly IPiece movingPiece;
        private readonly IPiece? killedPiece;

        // ==========================================
        // == Constructor ===========================
        // ==========================================
        public BoardWithMove(IBoardView inner, Move move)
        {
            this.inner = inner;
            this.move = move;
            inner.TryGetPieceAtPosition(move.From, out movingPiece!, out GameError error);
            inner.TryGetPieceAtPosition(move.From, out killedPiece, out error);
        }

        // ==========================================
        // == IBoardView Methods ====================
        // ==========================================
        public int GetHeight()
            => inner.GetHeight();

        public int GetWidth()
            => inner.GetWidth();

        public bool PositionInBoard(Position p)
            => inner.PositionInBoard(p);
        public IReadOnlyDictionary<PieceID, IPiece> GetPieces()
        {
            var pieceDict = new Dictionary<PieceID, IPiece>(inner.GetPieces());
            if (killedPiece != null)
                pieceDict.Remove(killedPiece.GetID());
            return pieceDict;
        }

        public IReadOnlyDictionary<PieceID, IPiece> GetPieces(TeamColor color)
        {
            var pieceDict = new Dictionary<PieceID, IPiece>(inner.GetPieces(color));
            if (killedPiece != null && killedPiece.GetColor() == color)
                pieceDict.Remove(killedPiece.GetID());
            return pieceDict;
        }


        public bool IsPositionOccupied(Position p)
        {
            if (p == move.From) return false;
            if (p == move.To) return true;
            return inner.IsPositionOccupied(p);
        }

        public bool IsPositionOccupiedUnsafe(Position p)
        {
            if (p == move.From) return false;
            if (p == move.To) return true;
            return inner.IsPositionOccupiedUnsafe(p);
        }

        public bool TryGetPieceAtPosition(
            Position p,
            [NotNullWhen(true)] out IPiece? piece,
            out GameError error)
        {
            if (p == move.From) { piece = null; error = GameError.None; return false; }
            if (p == move.To) { piece = movingPiece; error = GameError.None; return true; }
            return inner.TryGetPieceAtPosition(p, out piece, out error);
        }

        public IPiece GetPieceAtPositionUnsafe(Position p)
        {
            if (p == move.From) throw new InvalidOperationException("Tried unsafe get piece at empty position");
            if (p == move.To) return movingPiece;
            return inner.GetPieceAtPositionUnsafe(p);
        }


        public IEnumerable<IMoveSet> GetMoveSets(TeamColor color)
            => inner.GetMoveSets(color);

        public Position? GetKingPosition(TeamColor color)
            => movingPiece.GetPieceType() == PieceType.King
            && movingPiece.GetColor() == color
                ? move.To
                : inner.GetKingPosition(color);

        public bool HasCastlingRights(TeamColor color)
        {
            if (movingPiece.GetPieceType() == PieceType.King
                && movingPiece.GetColor() == color) return false;
            return inner.HasCastlingRights(color);
        }

        public IEnumerable<IPiece> GetCastleRooks(TeamColor color)
        {
            IEnumerable<IPiece> rookList = inner.GetCastleRooks(color);
            if (movingPiece.GetColor() == color
                && rookList.Contains(movingPiece))
                return rookList.Where(p => p != movingPiece);
            return rookList;
        }
    }
}
