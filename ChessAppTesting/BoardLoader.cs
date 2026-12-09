using ChessAppTesting.Pieces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics.CodeAnalysis;
using ChessAppTesting.Enums;
using ChessAppTesting.Records;
using ChessAppTesting.ChessBoards;

namespace ChessAppTesting
{
    // Class to handle loading the chessboard from a csv file
    public class BoardLoader
    {
        public static bool TryLoadFromCSV(
            string csvFilePath,
            [NotNullWhen(true)] out BaseChessBoard? board,
            out string error)
        {

            string[] lines;
            // Read the CSV file
            try
            { 
                lines = File.ReadAllLines(csvFilePath);
            }
            catch (Exception ex)
            {
                board = null;
                error = $"Error loading board from CSV: {ex.Message}";
                return false;
            }

            int max_x = 8; //TODO: Make variable as input parameter
            int max_y = 8;
            int x;
            int y;
            board = new BaseChessBoard(max_x, max_y);
            error = string.Empty;
            // Skip the header line and process each piece
            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    var parts = lines[i].Split(',');
                    if (parts.Length != 4)
                    {
                        throw new FormatException($"Invalid line format: {lines[i]}");
                    }

                    string colour = parts[0].Trim();
                    if (colour is not "W" and not "B")
                    {
                        throw new ArgumentException($"Invalid colour: {colour}");
                    }
                    string pieceType = parts[1].Trim();
                    if (pieceType is not "P" and not "N" and not "B" and not "R" and not "Q" and not "K")
                    {
                        throw new ArgumentException($"Invalid piece type: {pieceType}");
                    }

                    x = int.Parse(parts[2].Trim());
                    y = int.Parse(parts[3].Trim());
                    if (!board.PositionInBoard((x, y)))
                    {
                        throw new ArgumentOutOfRangeException($"Position out of bounds: ({x}, {y})");
                    }
                    if (board.IsPositionOccupied((x, y)))
                    {
                        throw new InvalidOperationException("Tried to place a piece at an occupied position.");
                    }

                    // Create a new piece based on the type and colour
                    ChessPiece piece = CreatePiece(board, colour, pieceType, x, y);
                }
                catch (Exception ex)
                {
                    error = $"Error processing line {i + 1}: {ex.Message}";
                    return false;
                }
            }
            return true;
        }

        public static ChessPiece CreatePiece(BaseChessBoard board, string colour, string pieceType, int x, int y)
        {
            if (colour is not "W" and not "B")
            {
                throw new ArgumentException($"Invalid colour: {colour}");
            }

            if (pieceType is not "P" and not "N" and not "B" and not "R" and not "Q" and not "K")
            {
                throw new ArgumentException($"Invalid piece type: {pieceType}");
            }

            var position = (x, y);

            if (!board.PositionInBoard(position))
            {
                throw new ArgumentException($"Position out of bounds: ({x}, {y})");
            }

            TeamColor color = colour == "W" ? TeamColor.White : TeamColor.Black;

            return pieceType switch
            {
                "P" => new Pawn(
                    board,
                    color,
                    (x, y)),
                "B" => new Bishop(
                    board,
                    color,
                    (x,y)),
                "R" => new Rook(
                    board,
                    color,
                    (x, y)),
                "N" => new Knight(
                    board,
                    color,
                    (x,y)),
                "Q" => new Queen(
                    board,
                    color,
                    (x, y)),
                // Add other piece types here as needed
                _ => throw new ArgumentException($"Unknown piece type: {pieceType}")
            };
        }
    }

  

}
