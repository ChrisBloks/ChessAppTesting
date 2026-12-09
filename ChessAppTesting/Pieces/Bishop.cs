using ChessAppTesting.Enums;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using ChessAppTesting.MoveSets;
using ChessAppTesting.ChessBoards;

namespace ChessAppTesting.Pieces
{
    public class Bishop : ChessPiece
    {

        [SetsRequiredMembers]
        public Bishop(
            BaseChessBoard board,
            TeamColor teamColor,
            Position position)
            : base(board, teamColor, PieceType.Bishop, [MoveSetInstances.Bishop], position)
        { }

    }
}
