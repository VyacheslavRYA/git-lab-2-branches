decimal a = 0, b = 0;
while (true)
{
    Console.WriteLine("1: ввести A | 2: ввести B | 3: + | 4: - | 5: * | 6: / | 0: выход");
    switch (Console.ReadLine())
    {
        case null: case "0": return;
        case "1": a = Calculator.ReadA(a); break;
        case "2": b = Calculator.ReadB(b); break;
        case "3": Console.WriteLine(Calculator.Add(a, b)); break;
        case "4": Console.WriteLine(Calculator.Subtract(a, b)); break;
        case "5": Console.WriteLine(Calculator.Multiply(a, b)); break;
        case "6": Console.WriteLine(Calculator.Divide(a, b)); break;
    }
}
