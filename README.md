# Game Management System

A small C# console program for managing game players and their characters. It is also a practical example of object-oriented programming.

## What it does

Create players, give them characters, and run turn-based battles between characters. The program runs in a text-based menu.

## Features

- Add, view, update, and remove players and characters
- Create Warrior, Mage, and Archer characters
- Battle two characters, with a chance to use a special ability
- Heal characters and keep track of player scores
- Show character details such as health, level, armor, mana, and arrows
- A graphical interface is planned for a future version

## Technical overview

The program is written in C# and uses the .NET console application model. It has no external package dependencies.

The code demonstrates:

- **Classes and inheritance:** Warrior, Mage, and Archer share common behavior from the Character base class.
- **Interfaces:** each character type implements special abilities.
- **Polymorphism:** each character type has its own attack behavior.
- **Encapsulation:** character values such as health and level are controlled through properties and methods.
- **Collections:** players and their characters are stored in lists while the program is running.

Player and character data is held in memory. It is not saved when the program closes.

## How to run

You need the .NET SDK installed.

1. Create a C# Console App with the .NET SDK.
2. Replace the generated `Program.cs` with the contents of `Game Management System.cs`.
3. Open a terminal in the console app folder and run:

   ```sh
   dotnet run
   ```

Follow the numbered menu options to use the program. Enter `0` to exit.
