using ChessAppTesting.Enums;
using ChessAppTesting.Pieces;
using ChessAppTesting.Structs;
using ChessAppTesting.ChessBoards;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Factories
{
    public static class PieceFactory
    {
        // ==========================================
        // == Main Method ===========================
        // ==========================================
        public static ChessPiece Create(BaseChessBoard board, PieceType type, TeamColor color, Position position)
            => type switch
            {
                PieceType.Pawn => new Pawn(board, color, position),
                PieceType.Bishop => new Bishop(board, color, position),
                PieceType.Knight => new Knight(board, color, position),
                PieceType.Rook => new Rook(board, color, position),
                PieceType.Queen => new Queen(board, color, position),
                PieceType.King => new King(board, color, position),
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };

        // ==========================================
        // == Helper Method =========================
        // ==========================================
        public static ChessPiece Create(BaseChessBoard board, (PieceType t, TeamColor c, Position p) pieceInfo)
            => Create(board, pieceInfo.t, pieceInfo.c, pieceInfo.p);
    }

}
