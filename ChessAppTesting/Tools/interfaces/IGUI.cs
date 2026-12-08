using ChessAppTesting.ChessBoards;
using System;
using System.Collections.Generic;
using System.Text;
using PlayerAction = ChessAppTesting.Records.PlayerAction;

namespace ChessAppTesting.Tools.interfaces
{
    public interface IGUI
    {
        PlayerAction Display(BaseChessBoard board);
    }
}
