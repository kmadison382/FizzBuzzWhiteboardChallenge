namespace FizzBuzz_Whiteboard_Challenge;

class Program
{
    public static string FizzBuzz(int n)
    {
        var answer = "";

        if (n % 3 == 0)
        {
            answer = "Fizz";
        }

        if (n % 5 == 0)
        {
            answer += "Buzz";
        }
        
        return answer;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Please enter a number.");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(FizzBuzz(n));
    }
}