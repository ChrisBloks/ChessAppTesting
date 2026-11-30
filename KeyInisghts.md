This document will describe some of the problems I've run into during this project, what insight I've gleaned from the problems and how I've solved(?) solved the issue.


## 1. Error Handling for chess pieces
**Issue:** It is expected that users will try to move pieces to invalid squares, or otherwise there may be subroutines which ask "to which squares may this piece move?".
Due to proper(?) error handling the game continues when an invalid square is queried. 
However, on each invalid query a string is generated like "Piece (x) may not move to square (y)".
This seems wasteful[^1] especially in cases like the querying subroutine where many invalid squares are queried and nothing is done with the error string.

**Insight:** Custom[^2] Error messages should only be generated when specifically asked for.

**Fix:** Create a GameError enum type (enums are ints under the hood and assignment is O(1)), and store the necessary information to build up a custom detailed error message in teh ChessBoard class.
Let ChessBoard remember: 1. the LastError given by a piece; 2. the piece that gave the error; and 3. where the piece tried moving to.
All three of these assignments are the assignment of an object reference [O(1)] and should be very quick.
Define a class GameErrorExtensions that, from there 3 information points can generate a meaningful error message, if requested.

## 2. Location Management and synchronization between pieces and the chessboard.
**Issue:** The location of an arbitrary piece is tracked in 2 locations: 1. In the 'Board' [2D-matrix of 'Square' objects] property of the ChessBoard; and 2. In the piece itself.
The reason for this is that it gives a straightforward way to answer 2 commonly asked questions: "Where is this piece?" (piece => location?) and "Is there a piece on this Square?" (location => piece?).
However, tracking the location of a piece in two seperate places introduces the possibility of desynchronization.

**Insight:** Assuming I want to keep both methods of querying a piece's location. They should always be updated together, in the same place.

**Fix:** Move both methods into ChessBoard by adding a 'PieceLocation' Dictionary which is a mapping of Piece => Position.
Any time a piece is moved, that command must pass through the ChessBoard, at which point ChessBoard updates both its 'Board' and its 'PieceLocations' together.

## 3. Unit(?) testing 
**Issue:** Over the course of developing my game, I've overhauled the way things work several times (such as how locations are managed) or how legal moves are calculates.
After each overhaul I need to test if my game still works (it doesn't) and if it fails, where it fails (difficult to find).

**Insight:** Setting up automated unit tests will allow me to quickly see if a change broke my game (it did) and if it did, they'll allow me to more quickly find and solve the bug[^3].

**Fix:** Instal xUnit and set up a testing project for my game. 
**


[^1]: Error messages would be only around ~10-20 characters depending on level of detail.
Truthfully the grand total impact might not be very high especially during a 'normal' turn-taking game.
However if I'd want to use this framework for any kind of searching then the cost of generating error messages might compound meaningfully.

[^2]: String literals are stored once and upon assignment a reference is given, which takes O(1) time.
Therefore, it's particularily the 'custom' messages that can only be generated at runtime that are important to not generate all the time.

[^3]: Another advantage is codefying the tests is that I don't have to remember all the intrecacies of how my program can fail. 
If I've written my tests diligently enough (I haven't), they should catch all the little ways things can sneakily fail without me needing to test/debug by hand.