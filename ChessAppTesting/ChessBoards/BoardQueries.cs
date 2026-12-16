using ChessAppTesting.Enums;
using ChessAppTesting.Structs;
using ChessAppTesting.MoveSets;
using ChessAppTesting.Pieces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.ChessBoards
{
    public static class BoardQueries
    {
        extension(IBoardView board)
        {
            public bool IsSquareAttacked(Position target, TeamColor byColor)
            {
                foreach (IMoveSet moveSet in board.GetMoveSets(byColor))
                    foreach (Position attackPosition in moveSet.GetSquaresAttacking(target, board))
                        if (board.TryGetPieceAtPosition(attackPosition, out IPiece? piece, out _)
                            && piece.Color == byColor
                            && piece.HasMoveSet(moveSet))
                            return true;
                return false;
            }

            public bool LeavesKingInCheck(Move move, TeamColor movingColor)
            {
                IBoardView boardWithMove = new BoardWithMove(board, move);

                if (boardWithMove.GetKingPosition(movingColor) is not Position kingPos)
                    return false;

                return boardWithMove.IsSquareAttacked(
                        target: kingPos,
                        byColor: movingColor.GetOpp());
            }

        }
    }
}
