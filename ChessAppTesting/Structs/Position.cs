using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Structs
{
    public readonly record struct Position(int X, int Y)
    {
        public static Position operator +(Position pos, MoveDelta d)
            => new(pos.X + d.Dx, pos.Y + d.Dy);

        public static MoveDelta operator -(Position pos1, Position pos2)
            => new(pos1.X - pos2.X, pos1.Y - pos2.Y);

        public static implicit operator Position((int x, int y) pos)
            => new(pos.x, pos.y);
    }
}
