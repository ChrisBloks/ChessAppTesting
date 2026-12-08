using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Enums
{
    public enum TeamColor
    {
        White = 0,
        Black = 1
    }

    public static class TeamColorExtensions
    {
        public static TeamColor GetOpp(TeamColor color) => color switch
        {
            TeamColor.White => TeamColor.Black,
            TeamColor.Black => TeamColor.White,
            _ => TeamColor.White,
        };
    }
}
