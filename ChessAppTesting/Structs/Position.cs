using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Structs
{
    public readonly record struct Position
    {
        // ==========================================
        // == Ptoperties ==========================
        // ==========================================
        public int X { get; init; }
        public int Y { get; init; }

        // ==========================================
        // == Constructors ==========================
        // ==========================================
        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Position(string coordinates)
        {
            if (coordinates.Length != 2) 
                throw new InvalidDataException($"'{coordinates}' is not a valid set of coordinates");
            this = FromNotation(coordinates);
        }

        // ==========================================
        // == instance Logic ========================
        // ==========================================
        public override string ToString()
        {
            return ToNotation(this);
        }

        // ==========================================
        // == Static Logic ==========================
        // ==========================================
        public static Position operator +(Position pos, MoveDelta d)
            => new(pos.X + d.Dx, pos.Y + d.Dy);

        public static MoveDelta operator -(Position pos1, Position pos2)
            => new(pos1.X - pos2.X, pos1.Y - pos2.Y);

        // For implicitly converting 2-tuples of ints to Position objects
        public static implicit operator Position((int x, int y) pos)
            => new(pos.x, pos.y);

        // For implicitly converting a string to a Position (constructor checks the validity)
        public static implicit operator Position(string coordinates)
            => new(coordinates);

        public static Position FromNotation(string square) 
            => new(char.ToUpper(square[0]) - 'A', square[1] - '1');

        public static string ToNotation(Position p)
            => $"{(char)('a' + p.X)}{1 + p.Y}";

    }
}
