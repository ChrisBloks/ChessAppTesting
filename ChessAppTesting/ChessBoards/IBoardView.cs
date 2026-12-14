using ChessAppTesting.Enums;
using ChessAppTesting.MoveSets;
using ChessAppTesting.Pieces;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace ChessAppTesting.ChessBoards
{
    public interface IBoardView
    {
        int GetHeight();
        int GetWidth();
        bool PositionInBoard(Position p);
        bool IsPositionOccupied(Position p);
        bool IsPositionOccupiedUnsafe(Position p);
        bool TryGetPieceAtPosition(
            Position p,
            [NotNullWhen(true)] out IPiece? piece);
        bool TryGetPieceAtPositionUnsafe(
            Position p,
            [NotNullWhen(true)] out IPiece? piece);
        Position GetKingPosition(TeamColor color);
        IEnumerable<IMoveSet> GetMoveSets(TeamColor color);
    }
}
