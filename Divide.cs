partial class Calculator { public static string Divide(decimal a, decimal b) => b == 0 ? "Деление на ноль" : (a / b).ToString(); }
