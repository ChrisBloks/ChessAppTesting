using ChessAppTesting.Tools;
using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Structs
{
    public readonly record struct MoveDelta(int Dx, int Dy)
    {
        public bool IsDiagonal => Math.Abs(Dx) == Math.Abs(Dy);
        public int XDistance => Math.Abs(Dx);
        public int YDistance => Math.Abs(Dy);
        public int StepCount => Math.Max(XDistance, YDistance);

        public bool IsUnitStep => StepCount == 1;

        public static MoveDelta operator +(MoveDelta A, MoveDelta B)
            => new(A.Dx + B.Dx, A.Dy + B.Dy);

        public static MoveDelta operator *(int B, MoveDelta A)
            => A * B;

        public static MoveDelta operator *(MoveDelta A, int B)
            => new(A.Dx * B, A.Dy * B);

        public static MoveDelta operator /(MoveDelta A, int B)
            => new(A.Dx / B, A.Dy / B);

        public static implicit operator MoveDelta((int x, int y) A)
            => new(A.x, A.y);

        public static MoveDelta CalculateDelta(Position A, Position B)
            => new(B.X - A.X, B.Y - A.Y);

        public MoveDelta Direction()
            => new(Math.Sign(Dx), Math.Sign(Dy));

        public MoveDelta Normalized()
            => this / Utils.GCD(this);

        public MoveDelta FlipHorizontally()
            => new(Dx, Dy * -1);

        public MoveDelta FlipVertically()
            => new(Dx * -1, Dy);
    }
}
