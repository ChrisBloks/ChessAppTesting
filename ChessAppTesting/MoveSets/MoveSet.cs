using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Text;
using ChessAppTesting.Enums;
using ChessAppTesting.Pieces;

namespace ChessAppTesting.MoveSets
{
    public interface IMoveSet
    {
        public abstract List<Position> GetLegalMoves(Piece piece, Position pos, ChessBoard board);
        public abstract bool IsLegalMove(Piece piece, MoveDelta moveDelta, ChessBoard board, out GameError error);
        public abstract bool IsLegalMove(Piece piece, Move move, ChessBoard board, out GameError error);
    }

    public static class MoveSetInstances
    {
        public static readonly IMoveSet WhitePawn = new PawnMoveSet(TeamColor.White);
        public static readonly IMoveSet BlackPawn = new PawnMoveSet(TeamColor.Black);
        public static readonly IMoveSet Bishop = new SimpleSlidingMoveSet(
            [(1,1), (1, -1), (-1, -1), (-1, 1)]);
        public static readonly IMoveSet Rook = new SimpleSlidingMoveSet(
            [(0, 1), (1, 0), (0, -1), (-1, 0)]);
        public static readonly IMoveSet Knight = new SimpleSteppingMoveSet(
            [(-1, 2), (1, 2), (2, 1), (2, -1), (-1, -2), (1, -2), (-2, 1), (-2, -1)]);
        public static readonly IMoveSet Queen = new SimpleSlidingMoveSet(
            [(1, 1), (1, -1), (-1, -1), (-1, 1), (0, 1), (1, 0), (0, -1), (-1, 0)]);
    }
}
