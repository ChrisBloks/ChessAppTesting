using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.MoveSets;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace ChessAppTesting.Pieces
{
    public class Knight : ChessPiece
    {
        [SetsRequiredMembers]
        public Knight(
            BaseChessBoard board,
            TeamColor teamColor,
            Position position)
            : base(board, teamColor, PieceType.Knight, [MoveSetInstances.Knight], position)
        {

        }
    }
}
