using ChessAppTesting.Pieces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices.Swift;
using System.Text;
using ChessAppTesting.Enums;
using ChessAppTesting.Records;
using ChessAppTesting.Structs;
using ChessAppTesting.MoveSets;
using ChessAppTesting.Tools.exceptions;
using System.Drawing;

namespace ChessAppTesting.ChessBoards
{


    // Class to represent the chessboard
    public class BaseChessBoard : IBoardView
    {
        // ==========================================
        // == Properties ============================
        // ==========================================
        // Pieces
        public Dictionary<PieceID, IPiece> Pieces { get; set; } = [];
        private Dictionary<PieceID, Position> PieceLocations { get; set; } = [];
        public HashSet<PieceID> WhitePieces { get; set; } = [];
        public HashSet<PieceID> BlackPieces { get; set; } = [];
        public HashSet<PieceID> WhiteCastleRooks = [];
        public HashSet<PieceID> BlackCastleRooks = [];
        public ChessPiece? WhiteKing { get; set; }
        public ChessPiece? BlackKing { get; set; }

        // Squares
        public int Width { get; init; }
        public int Height { get; init; }
        private Square[,] Board { get; set; }

        // Game logic information
        public bool WhiteKingMayCastle { get; set; } = true;
        public bool BlackKingMayCastle { get; set; } = true;

        private GameError LastError { get; set; } = GameError.None;
        private ChessPiece? LastPiece { get; set; } = null;
        private List<(IPiece piece, Move move)> MoveHistory { get; set; } = new();
        private HashSet<IMoveSet>? ActiveMovesets { get; set; } = null;

        // ==========================================
        // == Constructors ==========================
        // ==========================================
        public BaseChessBoard(int max_x = 8, int max_y = 8)
        {
            this.Width = max_x;
            this.Height = max_y;
            Board = new Square[this.Width, this.Height];

            for (int x = 0; x < this.Width; x++)
            {
                for (int y = 0; y < this.Height; y++)
                {
                    Board[x, y] = new Square
                    {
                        Coordinates = (x, y)
                    };
                }
            }
        }
        // ==========================================
        // == IBoardView Methods ====================
        // ==========================================

        public int GetHeight()
            => this.Height;

        public int GetWidth()
            => this.Width;

        public IReadOnlyDictionary<PieceID, IPiece> GetPieces()
            => Pieces;
        public IReadOnlyDictionary<PieceID, IPiece> GetPieces(TeamColor color)
        {
            HashSet<PieceID> idList = color switch
            {
                TeamColor.White => WhitePieces,
                TeamColor.Black => BlackPieces,
                _ => [],
            };

            Dictionary<PieceID, IPiece> result = new(idList.Count);
            foreach (var id in idList)
                result[id] = Pieces[id];
            return result;
        }

        public bool PositionInBoard(Position position)
            => position.X >= 0 &&
                position.X < Width &&
                position.Y >= 0 &&
                position.Y < Height;

        public bool IsPositionOccupied(Position position)
        {
            if (!PositionInBoard(position))
            {
                LastError = GameError.BoardPositionOutOfBounds;
                return false;
            }
            return IsPositionOccupiedUnsafe(position);
        }

        public bool IsPositionOccupiedUnsafe(Position position)
        {
            return Board[position.X, position.Y].ContainsPiece();
        }

        public bool TryGetPieceAtPosition(
            Position position,
            [NotNullWhen(true)] out IPiece? piece,
            out GameError error)
        {
            if (!TryGetPieceIDAtPosition(position, out PieceID pieceID, out error))
            {
                piece = null;
                return false;
            }
            return TryGetPieceByID(pieceID, out piece, out error);
        }

        public IPiece GetPieceAtPositionUnsafe(Position pos)
        {
            Board[pos.X, pos.Y].TryGetPiece(out PieceID pieceID);
            return Pieces[pieceID];
        }

        public Position? GetKingPosition(TeamColor color) => color switch
        {
            TeamColor.White => WhiteKing?.Position,
            TeamColor.Black => BlackKing?.Position,
            _ => throw new ArgumentOutOfRangeException(nameof(color))
        };

        public IEnumerable<IMoveSet> GetMoveSets(TeamColor color)
            => Pieces
                .Values
                .Where(p => p.Color == color)
                .SelectMany(p => p.PieceMoveSets)
                .ToHashSet();

        public bool HasCastlingRights(TeamColor color)
            => color switch
            {
                TeamColor.White => this.WhiteKingMayCastle,
                TeamColor.Black => this.BlackKingMayCastle,
                _ => false,
            };

        public IEnumerable<IPiece> GetCastleRooks(TeamColor color)
        {
            return color switch
            {
                TeamColor.White => WhiteCastleRooks.Select(id => Pieces[id]),
                TeamColor.Black => BlackCastleRooks.Select(id => Pieces[id]),
                _ => [],
            };
        }

        // ==========================================
        // == Mutation Methods ======================
        // ==========================================

        public bool TryHandleMovePiece(
            IPiece moving_piece,
            Move move,
            out MoveResult moveResult)
        {
            if (!PositionInBoard(move.To))
            {
                LastError = GameError.BoardPositionOutOfBounds;
                moveResult = new(LastError, MoveHistory.Last().move);
                return false;
            }

            // If this position is occupied, remove the occupying piece from existence
            if (IsPositionOccupiedUnsafe(move.To))
            {
                PieceID takenPieceID = GetPieceIDAtPosition(move.To);
                switch (Pieces[takenPieceID].Color)
                {
                    case TeamColor.White:
                        WhitePieces.Remove(takenPieceID);
                        break;
                    case TeamColor.Black:
                        BlackPieces.Remove(takenPieceID);
                        break;
                    default:
                        break;
                }
                Pieces.Remove(takenPieceID);
                PieceLocations.Remove(takenPieceID);
                ClearPieceAtPosition(move.To);
            }

            switch (moving_piece.Color)
            {
                case TeamColor.White:
                    if (moving_piece.PieceType == PieceType.King)
                        WhiteKingMayCastle = false;
                    else if (WhiteCastleRooks.Contains(moving_piece.ID))
                        WhiteCastleRooks.Remove(moving_piece.ID);
                    break;
                case TeamColor.Black:
                    if (moving_piece.PieceType == PieceType.King)
                        BlackKingMayCastle = false;
                    else if (BlackCastleRooks.Contains(moving_piece.ID))
                        BlackCastleRooks.Remove(moving_piece.ID);
                    break;
            }
            UpdatePiecePosition(
                piece: moving_piece,
                oldPos: move.From,
                newPos: move.To);
            MoveHistory.Add((moving_piece, move));
            LastError = GameError.None;
            moveResult = new(GameError.None, move);
            return true;
        }

        public bool TryAddPieceAtPosition(
            ChessPiece piece,
            Position position,
            out GameError error)
        {
            if (!PositionInBoard(position))
            {
                error = GameError.BoardPositionOutOfBounds;
                return false;
            }

            if (IsPositionOccupiedUnsafe(position))
            {
                error = GameError.BoardCannotPlacePieceOnOccupiedSquare;
                return false;
            }

            if (Pieces.ContainsKey(piece.ID))
            {
                error = GameError.BoardCannotAddSamePieceTwice;
                return false;
            }

            error = GameError.None;
            Pieces.Add(piece.ID, piece);
            switch (piece.Color)
            {
                case TeamColor.White:
                    WhitePieces.Add(piece.ID);
                    if (piece.GetPieceType() == PieceType.Rook)
                        WhiteCastleRooks.Add(piece.ID);
                    else if (piece.GetPieceType() == PieceType.King)
                        WhiteKing = piece;
                    break;
                case TeamColor.Black:
                    BlackPieces.Add(piece.ID);
                    if (piece.GetPieceType() == PieceType.Rook)
                        BlackCastleRooks.Add(piece.ID);
                    else if (piece.GetPieceType() == PieceType.King)
                        BlackKing = piece;
                    break;
                default:
                    break;
            }

            
            
            UpdatePiecePosition(
                piece: piece,
                oldPos: null,
                newPos: position);
            return true;
        }

        private void UpdatePiecePosition(IPiece piece, Position? oldPos, Position newPos)
            => UpdatePiecePosition(piece.ID, oldPos, newPos);

        private void UpdatePiecePosition(PieceID ID, Position? oldPos, Position newPos)
        {
            if (oldPos != null)
                ClearPieceAtPosition(oldPos.Value);
            PieceLocations[ID] = newPos;
            SetPieceAtPosition(ID, newPos);
        }


        // ==========================================
        // == Helper Methods ========================
        // ==========================================

        public bool TryGetWhiteMoves(
            out List<(PieceID, Move)> legalMoves,
            out GameError error)
        {
            return TryGetLegalMoves(
                WhitePieces,
                out legalMoves,
                out error);
        }

        public bool TryGetBlackMoves(
            out List<(PieceID, Move)> legalMoves,
            out GameError error)
        {
            return TryGetLegalMoves(
                BlackPieces,
                out legalMoves,
                out error);
        }

        public bool TryGetLegalMoves(
            IEnumerable<PieceID> pieces,
            out List<(PieceID, Move)> legalMoves,
            out GameError error)
        {
            legalMoves = [];
            error = GameError.None;

            IPiece? piece;
            foreach (PieceID pieceID in pieces)
            {
                if (!Pieces.TryGetValue(pieceID, out piece))
                {
                    error = GameError.BoardCannotFindPieceID;
                    continue;
                }
                Position startPos = piece.Position;
                foreach (Position targetPosition in piece.GetLegalMoves())
                {
                    legalMoves.Add((pieceID, (startPos, targetPosition)));
                }
            }
            return error == GameError.None;
        }

        public bool TryGetPieceIDAtPosition(
            Position position,
            out PieceID pieceID,
            out GameError error)
        {
            if (!PositionInBoard(position))
            {
                pieceID = PieceID.Empty;
                error = GameError.BoardPositionOutOfBounds;
                return false;
            }

            pieceID = GetPieceIDAtPosition(position);
            error = GameError.None;
            return pieceID != PieceID.Empty;
        }

        public bool TryGetPieceAtPositionUnchecked(
            Position position,
            [NotNullWhen(true)] out IPiece? piece,
            out GameError error)
        {
            if (!TryGetPieceIDAtPositionUnchecked(position, out PieceID pieceID, out error))
            {
                piece = null;
                return false;
            }
            return TryGetPieceByID(pieceID, out piece, out error);
        }

        public bool TryGetPieceIDAtPositionUnchecked(
            Position position,
            out PieceID pieceID,
            out GameError error)
        {
            pieceID = GetPieceIDAtPosition(position);
            error = GameError.None;
            return pieceID != PieceID.Empty;
        }

        public bool TryGetPieceByID(
            PieceID pieceID,
            [NotNullWhen(true)] out IPiece? piece,
            out GameError error)
        {
            if (!Pieces.TryGetValue(pieceID, out piece))
            {
                error = GameError.BoardCannotFindPieceID;
                return false;
            }
            error = GameError.None;
            return true;
        }

        public bool IsPositionOccupied(int x, int y)
            => IsPositionOccupied(new Position(x, y));

        private PieceID GetPieceIDAtPosition(Position position)
        {
            Board[position.X, position.Y].TryGetPiece(out PieceID pieceID);
            return pieceID;
        }

        public bool TryGetPiecePosition(ChessPiece piece, out Position pos)
            => TryGetPiecePosition(piece.ID, out pos);
        public bool TryGetPiecePosition(PieceID id, out Position pos)
            => PieceLocations.TryGetValue(id, out pos);
        private Position GetPiecePosition(ChessPiece piece)
            => GetPiecePosition(piece.ID);

        public Position GetPiecePosition(PieceID id)
            => PieceLocations.TryGetValue(id, out Position pos)
            ? pos
            : throw new PieceNotOnBoardException(id);

        private void ClearPieceAtPosition(Position position)
            => Board[position.X, position.Y].ClearPiece();
        private void SetPieceAtPosition(PieceID pieceID, Position position)
            => Board[position.X, position.Y].SetPiece(pieceID);
        private void SetPieceAtPosition(ChessPiece piece, Position position)
            => Board[position.X, position.Y].SetPiece(piece.ID);
        public bool IsVacantPosition(Position pos)
        {
            if (!PositionInBoard(pos))
                return false;
            return !IsPositionOccupiedUnsafe(pos);
        }
    }
}

    
