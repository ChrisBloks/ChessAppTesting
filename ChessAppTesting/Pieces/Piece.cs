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

namespace ChessAppTesting.Pieces
{


    // General class for all chess pieces
    public abstract class Piece
    {
        // == Static Properties ============================
        public static int PieceCount { get; private set; } = 0;

        // == Enums ============================
        

        // == Properties ============================
        public ChessBoard ParentBoard { get; }
        public PieceID ID { get; }
        public TeamColor Color { get; }
        public PieceType Type { get; } 
        public Position Position => ParentBoard.GetPiecePosition(ID);

        // == Game Logic ============================
        public List<IMoveSet> PieceMoveSets { get; init; }

        // == Constructors ==========================
        [SetsRequiredMembers]
        public Piece(
            ChessBoard parentBoard,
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
            ChessBoard board,
            out GameError error)
        {
            foreach(IMoveSet moveSet in PieceMoveSets)
                if (moveSet.IsLegalMove(this, move, board, out error))
                    return true;

            error = GameError.InvalidMoveForThisPiece;
            return false;
        }

        // ===================================
        public List<Position> GetLegalMoves() 
            => GetLegalMoves(
                Position,
                ParentBoard);

        public List<Position> GetLegalMoves(
            Position position,
            ChessBoard board)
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

        public bool TryRegularMove(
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
            return ParentBoard.TryHandleMovePiece(
                moving_piece: this,
                move: move,
                moveResult: out result);
        }
    }
}
