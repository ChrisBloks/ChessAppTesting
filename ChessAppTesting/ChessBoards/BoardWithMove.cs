using ChessAppTesting.Enums;
using ChessAppTesting.Pieces;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace ChessAppTesting.ChessBoards
{
    public sealed class BoardWithMove : IBoardView
    {
        private readonly IBoardView inner;
        private readonly Move move;
        private readonly ChessPiece movingPiece;

        public BoardWithMove(IBoardView inner, Move move)
        {
            this.inner = inner;
            this.move = move;
            inner.TryGetPieceAtPosition(move.From, out movingPiece!);  
        }

        public bool PositionInBoard(Position p) => inner.PositionInBoard(p);

        public bool TryGetPieceAtPosition(Position p, [NotNullWhen(true)] out ChessPiece? piece)
        {
            if (p == move.From) { piece = null; return false; }
            if (p == move.To) { piece = movingPiece; return true; }
            return inner.TryGetPieceAtPosition(p, out piece);
        }

        public Position KingPosition(TeamColor color)
            => movingPiece is King && movingPiece.Color == color
                ? move.To
                : inner.KingPosition(color);
    }
}
