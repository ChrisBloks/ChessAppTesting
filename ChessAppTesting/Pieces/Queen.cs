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
    public class Queen : ChessPiece
    {
        [SetsRequiredMembers]
        public Queen(
            BaseChessBoard board,
            TeamColor teamColor,
            Position position)
            : base(board, teamColor, PieceType.Queen, [MoveSetInstances.Queen], position)
        { }
    }
}
