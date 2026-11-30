using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Structs
{
    public readonly record struct Position(int X, int Y)
    {
        public static Position operator +(Position pos, MoveDelta d)
            => new(pos.X + d.Dx, pos.Y + d.Dy);

        public static implicit operator Position((int x, int y) pos)
            => new(pos.x, pos.y);
    }
}
