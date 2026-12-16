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
        // == Properties ============================
        // ==========================================
        BaseChessBoard ParentBoard { get; init; }
        PieceID ID { get; init; }
        TeamColor Color { get; init; }
        PieceType PieceType { get; init; }
        Position Position { get; }
        HashSet<IMoveSet> PieceMoveSets { get; init; }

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
    }

    public static class IPieceExtensions
    {
        extension(IPiece p1)
        {
            public MoveDelta GetDelta(IPiece p2)
                => p1.Position - p2.Position;
        }
    }
}
