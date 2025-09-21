using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Passwords");

        Console.WriteLine("Created a randomly generated Password");

        Random random = new Random();
        string smallChars = "abcdefghijklmnopqrstuvwxyz";
        string capitalChars = "ABCEFGHIJKLMNOPQRSTUVWXYZ";
        string numberChars = "1234567890";
        string symbolChars = "!@#$%^&*()_-+?<>:;'\"{}[]\\|/,.";
        string allChars = smallChars + symbolChars + capitalChars + numberChars;

        const int passwordLength = 14;

        string password = "";
        for (int i = 0; i <passwordLength; i++)
        {
            password += allChars[random.Next(allChars.Length)];
        }    

        Console.WriteLine(password);
        Console.ReadLine();

    }
        
}