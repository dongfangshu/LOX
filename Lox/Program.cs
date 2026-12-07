using Lox;

public class Program
{
    static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            throw new ArgumentException("参数错误 至少需要输入需要编译的文件");
        }
        var filePath = args[0];
        var script = File.ReadAllText(filePath);
        var scanner = new Scanner(script);
        scanner.ScanTokens();
        foreach (var token in scanner.Tokens)
        {
            Console.WriteLine(token.ToString());
        }
        return 0;
    }
    static void ThrowError(int line,string message)
    {
        Console.WriteLine($"Error: line {line}: {message}");
        Environment.Exit(1);
    }
}
