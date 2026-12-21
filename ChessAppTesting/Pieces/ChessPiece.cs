using ChessAppTesting.Enums;
using ChessAppTesting.Tools;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Text;
using ChessAppTesting.Records;
using ChessAppTesting.Structs;
using ChessAppTesting.MoveSets;
using ChessAppTesting.ChessBoards;

namespace ChessAppTesting.Pieces
{


    // General class for all chess pieces
    public abstract class ChessPiece : IPiece
    {
        // == Static Properties ============================
        public static int PieceCount { get; private set; } = 0;

        // ==========================================
        // == Properties ============================
        // ==========================================
        public BaseChessBoard ParentBoard { get; init; }
        public PieceID ID { get; init; }
        public TeamColor Color { get; init; }
        public PieceType PieceType { get; init; }
        public Position Position => ParentBoard.GetPiecePosition(ID);
        public HashSet<IMoveSet> PieceMoveSets { get; init; }
        public bool hasMoved = false;

        // ==========================================
        // == Constructors ==========================
        // ==========================================
        [SetsRequiredMembers]
        public ChessPiece(
            BaseChessBoard parentBoard,
            TeamColor color,
            PieceType pieceType,
            IEnumerable<IMoveSet> moveSets,
            Position position)
        {
            ID = new PieceID(color, pieceType, PieceCount);
            ParentBoard = parentBoard;
            Color = color;
            PieceType = pieceType;
            if (!parentBoard.TryAddPieceAtPosition(
                piece: this,
                position: position,
                error: out _))
            {
                throw new InvalidOperationException($"Failed to add piece {ID.toString()} to location {position}");
            }
            PieceMoveSets = [.. moveSets];
            PieceCount++;
        }

        // ==========================================
        // == Movement Logic ========================
        // ==========================================
        public virtual bool TryMove(
            Move move,
            out MoveResult result)
        {
            if (!IsLegalMove(
                move,
                ParentBoard,
                out GameError error))
            {
                result = new MoveResult(error, move);
                return false;
            }

            // Check if this move leaves the king in check
            if (ParentBoard.LeavesKingInCheck(move, Color))
            {
                result = new MoveResult(GameError.MoveLeavesKingInCheck, move);
                return false;
            }
            

            if (ParentBoard.TryHandleMovePiece(
                moving_piece: this,
                move: move,
                moveResult: out result))
            {
                hasMoved = true;
                return true;
            }
            return false;
        }

        public virtual bool TryMove(
            MoveDelta moveDelta,
            out MoveResult result)
            => TryMove((Position, Position + moveDelta), out result);

        public List<Position> GetLegalMoves(
            Position position,
            IBoardView board)
        {
            return [.. PieceMoveSets
                    .Select(moveSet => moveSet.GetLegalMoves(this, position, board))
                    .SelectMany(moves => moves)];
        }

        public List<Position> GetLegalAttacks(
            Position position,
            IBoardView board)
        {
            return [..PieceMoveSets
                    .Select(moveSet => moveSet.GetLegalAttacks(this, position, board))
                    .SelectMany(moves => moves)];
        }

        public bool IsLegalMove(
            Move move,
            IBoardView board,
            out GameError error)
        {
            error = GameError.None;
            foreach (IMoveSet moveSet in PieceMoveSets)
                if (moveSet.IsLegalMove(this, move, board, out error))
                    return true;

            return false;
        }

        public bool IsLegalAttack(
            Move move,
            IBoardView board,
            out GameError error)
        {
            error = GameError.None;
            foreach (IMoveSet moveSet in PieceMoveSets)
                if (moveSet.IsLegalAttack(this, move, board, out error))
                    return true;

            return false;
        }

        // ==========================================
        // == Redirects =============================
        // ==========================================
        public List<Position> GetLegalMoves()
            => GetLegalMoves(Position, ParentBoard);
        public List<Position> GetLegalAttacks()
            => GetLegalAttacks(Position, ParentBoard);
        public bool IsLegalMove(Move move, out GameError error)
            => IsLegalMove(move, ParentBoard, out error);
        public bool IsLegalAttack(Move move, out GameError error)
            => IsLegalAttack(move, ParentBoard, out error);
        public bool CanAttack(Position pos)
            => IsLegalAttack((this.Position, pos), ParentBoard, out _);
        // ==========================================
        // == Getters ===============================
        // ==========================================
        public PieceID GetID()
            => this.ID;
        public TeamColor GetColor()
            => this.Color;
        public PieceType GetPieceType()
            => this.PieceType;
        public Position GetPosition()
            => this.Position;
        public bool HasMoveSet(IMoveSet moveset)
            => this.PieceMoveSets.Contains(moveset);
    }
}
