# Number Guessing Game

A console-based number guessing game. The computer picks a secret number between 1 and 100, and you try to guess it within a limited number of attempts.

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

## How to run

```zsh
dotnet run --project GuessTheNumber
```

## Environment

- .NET SDK 10.0.405
- macOS 27.2.1
- Apple M5 (arm64)
- JetBrains Rider

## Notes

- The game keeps track of every round’s result (attempts used, or -1 for a loss).
- The “best result” is the smallest number of attempts used in any winning round.
