# OldPhonePad

A program that simulates the behavior of old phone keypads where users had to press a button multiple times to select a specific letter. This project recreates the nostalgic text input method used in early mobile phones.

## Project Structure

The project consists of an App and a Tests folders, respectively `OldPhonePadApp/` and `OldPhonePadTests/`.

- The main class is located in `OldPhonePadApp/OldPhonePad.cs`
- The corresponding test class in `OldPhonePadTests/OldPhonePadTests.cs`

The project uses version 9.0 of .NET.

## Features

- Simulates multi-tap input on classic phone keypads
- Supports backspace and pause functionality
- Converts input sequences into readable text
- Includes comprehensive unit tests

## How It Works

### Keypad Layout

- Between one and four characters / actions are available per key
- Press a button multiple times to cycle through its letters
- Space (' ') acts as a pause to type two characters from the same button
- Asterisk (*) is backspace
- Hash (#) sends the message

## Test Coverage

The project maintains high test coverage with:

### Unit Tests
- Single and multiple button presses
- Pause handling between same-button characters
- Complete word typing with corrections
- Character wrapping when pressing beyond available letters
- Edge cases (empty inputs, null sequences, missing `#`)

## Usage

### Build

`dotnet build`

### Run the App

`dotnet run --project OldPhonePadApp`

Then enter a typing sequence ending with `#`

### Running the Tests

`dotnet test`

## Examples Explained

**`"33#"` → `"E"`**
- Press '3' twice to get 'E' (D, E, F)

**`"227*#"` → `"B"`**
- Press '2' twice: B
- Press '7' once: P  
- *: removes P

**`"4433555 555666#"` → `"HELLO"`**
- 44: H
- 33: E
- 555: L
- (space to pause)
- 555: L
- 666: O

**`"8 88777444666*664#"` → `"TURING"`**
- 8: T
- (space to pause)
- 88: U
- 777: R
- 444: I
- 666: O
- *: removes O
- 66: N
- 4: G