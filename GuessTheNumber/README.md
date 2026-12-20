# Number Guessing Game

A simple console-based number guessing game written in C#. The computer picks a secret number between 1 and 100, and you try to guess it within a limited number of attempts.

## Features

- Secret number randomly chosen between 1 and 100
- Maximum of 7 attempts per round
- Helpful feedback: “Too high!” or “Too low!”
- Remaining attempts shown after each valid guess
- Invalid input (non-numbers or out-of-range values) does **not** count as an attempt
- Play multiple rounds
- Statistics shown at the end:
  - Total number of games played
  - Best result (fewest attempts used to win)
  - Number of games won

## How to Play

1. Run the program.
2. Enter a number between 1 and 100 when prompted.
3. Use the “Too high!” / “Too low!” hints to guide your next guess.
4. You win if you guess the secret number within 7 attempts.
5. After each round you can choose to play again (`y`) or quit (`n`).
6. When you quit, the program displays your statistics for the session.

## Requirements

- [.NET 6+](https://dotnet.microsoft.com/download) (or later)

## Running the Game

```bash
# From the project directory
dotnet run
```

Or build and run the executable:

```bash
dotnet build
dotnet bin/Debug/net6.0/YourProjectName.dll   # adjust path/name as needed
```

## Project Structure

```
Program.cs          # Main game logic, play loop, and statistics
```

## Notes

- The game keeps track of every round’s result (attempts used, or -1 for a loss).
- Statistics are calculated only from the current session (they are not saved between runs).
- The “best result” is the smallest number of attempts used in any winning round.

Enjoy the game!