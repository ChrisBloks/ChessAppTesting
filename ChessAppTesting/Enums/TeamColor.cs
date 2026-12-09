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
        extension(TeamColor color)
        {
            public TeamColor GetOpp() => color switch
            {
                TeamColor.White => TeamColor.Black,
                TeamColor.Black => TeamColor.White,
                _ => TeamColor.White,
            };
        }
        
    }
}
