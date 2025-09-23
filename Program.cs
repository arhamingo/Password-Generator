using System;
using System.IO;
using System.Text.Json;

public class Credentials
{
    public string SiteURL { get; set; }
    public string Username{ get; set; }
    public string Password{ get; set; }
    public string Note{ get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Passwords");

        Console.WriteLine("Enter a username or an email (optional):");
        var username = Console.ReadLine();

        Console.WriteLine("Enter a website (optional):");
        var URL = Console.ReadLine();

        Console.WriteLine("Enter a note (optional):");
        var note = Console.ReadLine();
        Random random = new Random();

        const int passwordLength = 14;

        string smallChars = "abcdefghijklmnopqrstuvwxyz";
        string capitalChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string numberChars = "0123456789";
        string symbolChars = "!@#$%^&*()_-+?<>:;'\"{}[]\\|/,.";
        string allChars = smallChars + capitalChars + numberChars + symbolChars;

        char[] password = new char[passwordLength];

        password[0] = smallChars[random.Next(smallChars.Length)];
        password[1] = capitalChars[random.Next(capitalChars.Length)];
        password[2] = symbolChars[random.Next(symbolChars.Length)];
        password[3] = numberChars[random.Next(numberChars.Length)];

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

        Console.WriteLine("Generated Password: " + finalPassword);

        var credentials = new Credentials
        {
            SiteURL = URL,
            Username = username,
            Password = finalPassword,
            Note = note
        };

        try
        {
            string path = "passwords.json";
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(credentials, options);
            File.AppendAllText(path, jsonString + Environment.NewLine);
            Console.WriteLine("Credentials JSON saved to file: " + path);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error writing to file: " + ex.Message);
        }




        Console.ReadLine();
    }
}