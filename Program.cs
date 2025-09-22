using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("Passwords");

        Console.WriteLine("Created a randomly generated Password");

        Random random = new Random();
        string smallChars = "abcdefghijklmnopqrstuvwxyz";
        string capitalChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string numberChars = "1234567890";
        string symbolChars = "!@#$%^&*()_-+?<>:;'\"{}[]\\|/,.";
        string allChars = smallChars + symbolChars + capitalChars + numberChars;

        char[] password = new char[passwordLength];

        password[0] = smallChars[random.Next(smallChars.Length)];
        password[1] = capitalChars[random.Next(capitalChars.Length)];
        password[2] = numberChars[random.Next(numberChars.Length)];
        password[3] = symbolChars[random.Next(symbolChars.Length)];


        const int passwordLength = 14;
        for (int i = 4; i < passwordLength; i++)
        {
            password[i] = allChars[random.Next(allChars.Length)];
        }

        for (int i = password.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
                char temp = password[i];
                password[i] = password[j];
                password[j] = temp;
        }    


        string finalPassword = new string(password);


        Console.WriteLine(finalPassword);
        File.AppendAllText(@"C:\Users\hammer\Development\Passwords\bin\Debug\net9.0\password.txt", finalPassword + Environment.NewLine);
        Console.ReadLine();

    }
        
}