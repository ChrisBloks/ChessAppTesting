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
            [NotNullWhen(true)] out IPiece? piece,
            out GameError error);
        IPiece GetPieceAtPositionUnsafe(
            Position p);
        IEnumerable<IMoveSet> GetMoveSets(TeamColor color);
        Position GetKingPosition(TeamColor color);
        bool HasCastlingRights(TeamColor color);
        IEnumerable<IPiece> GetCastleRooks(TeamColor color);
        bool IsSquareAttacked(Position pos, TeamColor byColor);
    }
}
