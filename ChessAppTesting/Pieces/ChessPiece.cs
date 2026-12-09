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

        // == Properties ============================
        public BaseChessBoard ParentBoard { get; }
        public PieceID ID { get; }
        public TeamColor Color { get; }
        public PieceType Type { get; } 
        public Position Position => ParentBoard.GetPiecePosition(ID);

        // == Game Logic ============================
        public List<IMoveSet> PieceMoveSets { get; init; }

        public bool hasMoved = false;

        // == Constructors ==========================
        [SetsRequiredMembers]
        public ChessPiece(
            BaseChessBoard parentBoard,
            TeamColor color,
            PieceType pieceType,
            List<IMoveSet> moveSets,
            Position position)
        {
            ID = new PieceID(color, pieceType, PieceCount);
            ParentBoard = parentBoard;
            Color = color;
            Type = pieceType;
            if (!parentBoard.TryAddPieceAtPosition(
                piece: this,
                position: position,
                error: out _))
            {
                throw new InvalidOperationException($"Failed to add piece {ID} to location {position}");
            }
            PieceMoveSets = moveSets;
            PieceCount++;
        }

        // == Methods ===============================
        // For handling actual moves on the current board
        internal bool IsLegalMove(
            Position destination,
            out GameError error)
            => IsLegalMove(
                move: (Position, destination),
                board: ParentBoard,
                error: out error);

        // For handling hypothetical moves on virtual boards 
        internal bool IsLegalMove(
            Move move,
            IBoardView board,
            out GameError error)
        {
            error = GameError.None;
            foreach(IMoveSet moveSet in PieceMoveSets)
                if (moveSet.IsLegalMove(this, move, board, out error))
                    return true;

            return false;
        }

        // ===================================
        public List<Position> GetLegalMoves() 
            => GetLegalMoves(
                Position,
                ParentBoard);

        public List<Position> GetLegalMoves(
            Position position,
            IBoardView board)
        {
            return [.. PieceMoveSets
                    .ConvertAll(moveSet => moveSet.GetLegalMoves(this, position, board))
                    .SelectMany(moves => moves)];
        }

        // ===================================
        public bool TryRegularMove(
            MoveDelta moveDelta,
            out MoveResult result)
            => TryRegularMove(
                new Move(Position, moveDelta),
                out result);

        public bool TryRegularMove(
            Position from,
            Position to,
            out MoveResult result) 
            => TryRegularMove(
                new Move(from, to),
                out result);

        public virtual bool TryRegularMove(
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

        public bool HasMoveSet(IMoveSet moveset)
            => PieceMoveSets.Contains(moveset);

        public bool CouldAttack(Position pos)
            => CouldAttack(pos, ParentBoard);

        public bool CouldAttack(Position targetPos, IBoardView board)
        {
            Move move = (this.Position, targetPos);
            return PieceMoveSets.Any(moveset => moveset.IsLegalAttack(this, move, board, out _));
        }
    }
}
