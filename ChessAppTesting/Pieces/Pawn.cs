using ChessAppTesting.ChessBoards;
using ChessAppTesting.Enums;
using ChessAppTesting.MoveSets;
using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ChessAppTesting.Pieces
{
    public class Pawn : ChessPiece
    {
        [SetsRequiredMembers]
        public Pawn(
            BaseChessBoard board, 
            TeamColor teamColor, 
            Position position) 
            : base(board, teamColor, PieceType.Pawn, GetMoveSet(teamColor), position)

        { }

        private static List<IMoveSet> GetMoveSet(TeamColor color) 
            => color switch
        {
            TeamColor.White => [MoveSetInstances.WhitePawn],
            TeamColor.Black => [MoveSetInstances.BlackPawn],
            _ => throw new InvalidDataException($"color \"{color}\" not recognized in Pawn constructor!")
        };
    }
}
