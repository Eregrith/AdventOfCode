// See https://aka.ms/new-console-template for more information
using AdventOfCode._2026.Days;
using AdventOfCode.Elves.IOHelpers;

Console.WriteLine("Advent Of Code 2026 !");
Console.WriteLine("We have to save christmas !");


PuzzleInputHelper puzzleInputHelper = new PuzzleInputHelper();

Day01 day = new Day01(puzzleInputHelper);

day.Part1();

day.Part2();

Console.WriteLine("That's one step further towards saving christmas ! YAY !");