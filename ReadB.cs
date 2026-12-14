partial class Calculator { public static decimal ReadB(decimal value) => decimal.TryParse(Console.ReadLine(), out var number) ? number : value; }
