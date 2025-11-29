using System;

namespace PalindromeFunction
{
    public class Program
    {
        static void Main(string[] args)
        {
            var service = new PalindromeService();

            string word = "ararara";
            if (service.IsPalindrome(word))
            {
                Console.WriteLine($"{word} é palíndromo");
            }
            else
            {
                Console.WriteLine($"{word} não é palíndromo");
            }
        }
    }
}