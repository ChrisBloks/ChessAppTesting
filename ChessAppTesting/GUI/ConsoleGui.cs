using ChessAppTesting.ChessBoards;
using ChessAppTesting.Records;
using ChessAppTesting.Pieces;
using ChessAppTesting.Tools.interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using PlayerAction = ChessAppTesting.Records.PlayerAction;

namespace ChessAppTesting.GUI
{
    public class ConsoleGui : IGUI
    {
        private static readonly Lazy<ConsoleGui> _instance = new(() => new ConsoleGui());
        public static ConsoleGui Instance => _instance.Value;
        private ConsoleGui() { }

        public PlayerAction Display(BaseChessBoard board)
        {
            DisplayBoard(board);
            DisplayUI();
            PlayerAction command = ReadUserInput(board);

            return command;
        }


        // ========================================
        // DISPLAY GAME STATE
        // ========================================
        public void DisplayBoard(BaseChessBoard chessBoard)
        {
            for (int y = chessBoard.Height - 1; y >= 0; y--)
            {
                for (int x = 0; x < chessBoard.Width; x++)
                {
                    bool isLightSquare = (x + y) % 2 == 0;
                    ConsoleColor bg_color = isLightSquare ? ConsoleColor.Gray : ConsoleColor.DarkGray;
                    ConsoleColor fg_ex_color = !isLightSquare ? ConsoleColor.Gray : ConsoleColor.DarkGray;
                    if (chessBoard.TryGetPieceAtPosition((x, y), out var piece, out _))
                    {
                        DisplayPiece(
                            piece,
                            bg_color
                        );
                    }
                    else
                    {
                        WriteColoredText(
                            "[ ]",
                            fg: fg_ex_color,
                            bg: bg_color
                        );
                    }
                }
                // At the end of the Board print the row number
                Console.Write($" {y+1}");
                Console.WriteLine();
            }
            // At the bottom of the Board, print the column name
            Console.WriteLine(" A  B  C  D  E  F  G  H ");
        }

        public void DisplayPiece(IPiece piece, ConsoleColor bg_color)
        {
            WriteColoredText(
                $"[{GetPieceSymbol(piece.PieceType)}]",
                fg: GetTeamTextColor(piece.Color),
                bg: bg_color
            );
        }

        public void WriteColoredText(string text, ConsoleColor? fg = null, ConsoleColor? bg = null)
        {
            if (fg is not null) Console.ForegroundColor = fg.Value;
            if (bg is not null) Console.BackgroundColor = bg.Value;
            Console.Write(text);
            Console.ResetColor();
        }

        public string GetPieceSymbol(Enums.PieceType pieceType)
        {
            return pieceType switch
            {
                Enums.PieceType.Pawn => "P",
                Enums.PieceType.Knight => "N",
                Enums.PieceType.Bishop => "B",
                Enums.PieceType.Rook => "R",
                Enums.PieceType.Queen => "Q",
                Enums.PieceType.King => "K",
                _ => "?"
            };
        }

        public ConsoleColor GetTeamTextColor(Enums.TeamColor teamColor)
        {
            return teamColor switch
            {
                Enums.TeamColor.White => ConsoleColor.White,
                Enums.TeamColor.Black => ConsoleColor.DarkYellow,
                _ => ConsoleColor.Gray
            };
        }

        // ========================================
        // DISPLAY USER INTERFACE
        // ========================================
        public void DisplayUI()
        {
            //Console.WriteLine("Press any key to continue...");
            //Console.WriteLine("=== Chess Game ===");
            Console.WriteLine("Commands:");
            Console.WriteLine("  ['move' <from_x> <from_y> <to_x> <to_y>] - Move a piece");
            Console.WriteLine("  ['q']['quit'] - Exit the game");
            Console.WriteLine();
        }

        // ========================================
        // HANDLE USER INPUT
        // ========================================
        public PlayerAction ReadUserInput(BaseChessBoard board)
        {
            while (true)
            {
                if (TryReadUserInput(out var input, out var error) &&
                    TryInterpretCommand(board, input, out var command, out error))
                {
                    return command;
                }

                Console.WriteLine(error);   // runs only when one of the steps failed
            }
        }

        private bool TryReadUserInput(out string user_input, out string error)
        {
            Console.WriteLine("Command: ");
            user_input = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(user_input))
            {
                Console.WriteLine("Empty command, please try again.");
                error = "Command cannot be empty.";
                return false;
            }
            error = string.Empty;
            return true;
        }

        private bool TryInterpretCommand(BaseChessBoard board, string userInput, [NotNullWhen(true)] out PlayerAction? command, out string error)
        {
            error = "";
            userInput = userInput.Trim().ToLowerInvariant();
            var parts = userInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            (int x, int y) from_coords = (-1, -1);
            (int x, int y) to_coords = (-1, -1);

            switch (parts)
            {
                case ["quit"] or ["q"]:
                    command = new PlayerAction.Quit();
                    return true;

                case ["move", var from, var to]:
                    if (TryParseAsCoordinates(from, out from_coords) &&
                        TryParseAsCoordinates(to, out to_coords))
                    {
                        command = new PlayerAction.MoveAction(from_coords, to_coords);
                        return true;
                    }
                    else
                    {
                        command = null;
                        error = "Invalid coordinates.";
                        return false;
                    }
                case ["take", var from, var to]:
                    if (TryParseAsCoordinates(from, out from_coords) &&
                        TryParseAsCoordinates(to, out to_coords))
                    {
                        command = new PlayerAction.TakeAction(from_coords, to_coords);
                        return true;
                    }
                    else
                    {
                        command = null;
                        error = "Invalid coordinates.";
                        return false;
                    }
                case ["help"] or ["h"]:
                    command = null;
                    error = "Valid commands: ['q', 'quit', 'move A1 B2', 'h', 'help']";
                    return false;

                default:
                    command = null;
                    error = "Invalid command.";
                    return false;
            }
        }

        private static bool TryParseAsCoordinates(string input, out (int x, int y) coordinates)
        {
            coordinates = default;

            if (input is not [var file, var rank] ||
                !char.IsAsciiLetter(file) ||
                !char.IsAsciiDigit(rank))
            {
                return false;
            }

            coordinates = (char.ToLowerInvariant(file) - 'a', rank - '1');
            return true;
        }


    }
}
