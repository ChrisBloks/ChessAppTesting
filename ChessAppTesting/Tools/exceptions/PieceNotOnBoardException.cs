using ChessAppTesting.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Tools.exceptions
{
    public class PieceNotOnBoardException : InvalidOperationException
    {
        public PieceID PieceID { get; }

        public PieceNotOnBoardException(PieceID pieceID)
            : base($"Piece '{pieceID}' is not on the board.")
        {
            PieceID = pieceID;
        }
    }
}
