using System;
using System.Collections.Generic;
using System.Text;

namespace ChessAppTesting.Tests
{
    internal static class BoardLoaderHelper
    {
        public static string PathFor(string csvName) =>
            Path.Combine(AppContext.BaseDirectory, "TestBoardStateCSV", csvName);
    }
}
