partial class Calculator { public static decimal ReadA(decimal value) => decimal.TryParse(Console.ReadLine(), out var number) ? number : value; }
