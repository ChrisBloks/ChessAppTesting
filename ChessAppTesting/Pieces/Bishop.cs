using ChessAppTesting.Enums;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using ChessAppTesting.MoveSets;

namespace ChessAppTesting.Pieces
{
    public class Bishop : Piece
    {

        [SetsRequiredMembers]
        public Bishop(
            ChessBoard board,
            TeamColor teamColor,
            Position position)
            : base(board, teamColor, PieceType.Bishop, [MoveSetInstances.Bishop], position)
        { }

    }
}
