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
    public class Rook : ChessPiece
    {
        [SetsRequiredMembers]
        public Rook(
            BaseChessBoard board,
            TeamColor teamColor,
            Position position)
            : base(board, teamColor, PieceType.Rook, [MoveSetInstances.Rook], position)
        { }
    }
}
