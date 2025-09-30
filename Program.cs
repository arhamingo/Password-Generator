using System;
using System.IO;
using System.Text.Json;
using System.Text.Encodings.Web;

public class Credentials
{
    public string SiteURL { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string Note { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Passwords");

        Console.WriteLine("Enter a website (optional):");
        var URL = Console.ReadLine();

        Console.WriteLine("Enter a username(optional):");
        var username = Console.ReadLine();

        Console.WriteLine("Enter an email (optional):");
        var email = Console.ReadLine();

        Console.WriteLine("Enter a note (optional):");
        var note = Console.ReadLine();

        Random random = new Random();

        Console.WriteLine("Would you like to generate a password? (y/n)");
        var choice = Console.ReadLine();

        string finalPassword = null;

        string smallChars = "abcdefghijklmnopqrstuvwxyz";
        string capitalChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string numberChars = "0123456789";
        string symbolChars = "!@#$%^&*()_-+?<>:;'\"{}[]\\|/,.";
        string allChars = smallChars + capitalChars + numberChars + symbolChars;

        char[] password = new char[14]; // Assuming passwordLength is 14 as before

        password[0] = smallChars[random.Next(smallChars.Length)];
        password[1] = capitalChars[random.Next(capitalChars.Length)];
        password[2] = symbolChars[random.Next(symbolChars.Length)];
        password[3] = numberChars[random.Next(numberChars.Length)];

        switch (choice)
        {
            case "n":
                {
                    Console.WriteLine("Enter your password:");
                    var passwordInput = Console.ReadLine();
                    finalPassword = passwordInput;
                    Console.WriteLine("Password saved!");
                    break;
                }

            case "y":
                {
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

                    finalPassword = new string(password);
                    Console.WriteLine("Generated Password: " + finalPassword);
                    break;
                }

            default:
                {
                    Console.WriteLine("Invalid choice. Please enter 'y' or 'n'.");
                    return;
                }
        }


        var credentials = new Credentials
        {
            SiteURL = URL,
            Username = username,
            Email = email,
            Password = finalPassword,
            Note = note
        };

        try
        {
            List<Credentials> allCredentials = new List<Credentials>();
            string path = "passwords.json";
            if (File.Exists(path))
            {
                string existingJson = File.ReadAllText(path);
                try
                {
                    allCredentials = JsonSerializer.Deserialize<List<Credentials>>(existingJson) ?? new List<Credentials>();
                }
                catch
                {
                    allCredentials = new List<Credentials>();
                }
            }
            allCredentials.Add(credentials);
            var options = new JsonSerializerOptions 
                { WriteIndented = true,
                  Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
            string jsonString = JsonSerializer.Serialize(allCredentials, options);
            File.WriteAllText(path, jsonString);
            Console.WriteLine("Credentials JSON saved to file: " + path);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error writing to file: " + ex.Message);
        }

        Console.ReadLine();
    }
}
