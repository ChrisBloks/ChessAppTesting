using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.MoveSets;
using ChessAppTesting.Records;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace ChessAppTesting.Pieces
{
    public class King : ChessPiece
    {
        [SetsRequiredMembers]
        public King(
            BaseChessBoard board,
            TeamColor teamColor,
            Position position)
            : base(board, teamColor, PieceType.King, [MoveSetInstances.King], position)
        {

        }

        public override bool TryRegularMove(Move move, out MoveResult result)
        {
            if (!IsLegalMove(
                move,
                ParentBoard,
                out GameError error))
            {
                result = new MoveResult(error, move);
                return false;
            }

            MoveDelta moveDelta = move.ToDelta();
            if (KingMoveSet.GetCastleMoves().Contains(moveDelta))
            {
                if (!KingMoveSet.IsRookAvailable(this, moveDelta, ParentBoard, out ChessPiece? rook))
                {
                    result = new MoveResult(GameError.MoveConditionsNotMet, move);
                    return false;
                }

                if (!KingMoveSet.TryGetMovedOverSquare(this, moveDelta, out Position? newRookPosition))
                {
                    result = new MoveResult(GameError.MoveConditionsNotMet, move);
                    return false;
                }

                if (!ParentBoard.TryHandleMovePiece(
                   moving_piece: rook,
                   move: new Move(rook.Position, newRookPosition.Value),
                   moveResult: out result))
                {
                    return false;
                }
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
    }
}
