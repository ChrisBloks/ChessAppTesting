using ChessAppTesting.Enums;
using ChessAppTesting.MoveSets;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace ChessAppTesting.Pieces
{
    public class Rook : Piece
    {
        [SetsRequiredMembers]
        public Rook(
            ChessBoard board,
            TeamColor teamColor,
            Position position)
            : base(board, teamColor, PieceType.Rook, [MoveSetInstances.Rook], position)
        { }
    }
}
