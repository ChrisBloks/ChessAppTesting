using ChessAppTesting.Enums;
using ChessAppTesting.Records;
using ChessAppTesting.Structs;
using ChessAppTesting.ChessBoards;
using ChessAppTesting.MoveSets;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Pieces
{
    public interface IPiece
    {
        // ==========================================
        // == Game Logic ============================
        // ==========================================
        bool TryMove(Move move, out MoveResult result);
        List<Position> GetLegalMoves(Position position, IBoardView board);
        List<Position> GetLegalAttacks(Position position, IBoardView board);
        bool IsLegalMove(Move move, IBoardView board, out GameError error);
        bool IsLegalAttack(Move move, IBoardView board, out GameError error);
        bool HasMoveSet(IMoveSet moveset);

        // ==========================================
        // == Redirects =============================
        // ==========================================
        List<Position> GetLegalMoves();
        List<Position> GetLegalAttacks();
        bool IsLegalMove(Move move, out GameError error);
        bool IsLegalAttack(Move move, out GameError error);
        bool CanAttack(Position pos);

        // ==========================================
        // == Getters ===============================
        // ==========================================
        PieceID GetID();
        TeamColor GetColor();
        PieceType GetPieceType();
        Position GetPosition();
        IEnumerable<IMoveSet> GetMoveSets();
    }

    public static class IPieceExtensions
    {
        extension(IPiece p1)
        {
            public MoveDelta GetDelta(IPiece p2)
                => p1.GetPosition() - p2.GetPosition();
        }
    }
}
