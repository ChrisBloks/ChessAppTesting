using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Text;
using ChessAppTesting.Enums;
using ChessAppTesting.Pieces;
using ChessAppTesting.ChessBoards;

namespace ChessAppTesting.MoveSets
{
    public interface IMoveSet
    {
        public abstract IEnumerable<Position> GetLegalMoves(
            IPiece piece,
            Position pos,
            IBoardView board);

        public abstract IEnumerable<Position> GetLegalAttacks(
            IPiece piece,
            Position pos,
            IBoardView board);

        public abstract bool IsLegalMove(
            IPiece piece,
            MoveDelta moveDelta,
            IBoardView board,
            out GameError error);

        public abstract bool IsLegalMove(
            IPiece piece,
            Move move,
            IBoardView board,
            out GameError error);

        public abstract bool IsLegalAttack(
            IPiece piece,
            MoveDelta moveDelta,
            IBoardView board,
            out GameError error);

        public abstract bool IsLegalAttack(
            IPiece piece,
            Move move,
            IBoardView board,
            out GameError error);

        public abstract IEnumerable<Position> GetSquaresAttacking(
            Position targetPos,
            IBoardView board);
    }


}
