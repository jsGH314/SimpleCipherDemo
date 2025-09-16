using System;

class Program
{
    static void Main(string[] args)
    {
        // Example plaintext
        string plaintext = "helloworld";

        // Create a cipher with a random key
        SimpleCipher cipher = new SimpleCipher();
        Console.WriteLine($"Random Key: {cipher.Key}");

        // Encode the plaintext
        string encoded = cipher.Encode(plaintext);
        Console.WriteLine($"Encoded: {encoded}");

        // Decode the ciphertext
        string decoded = cipher.Decode(encoded);
        Console.WriteLine($"Decoded: {decoded}");

        // Test with a custom key
        string customKey = "abcde";
        SimpleCipher customCipher = new SimpleCipher(customKey);
        Console.WriteLine($"\nCustom Key: {customKey}");

        string customEncoded = customCipher.Encode(plaintext);
        Console.WriteLine($"Encoded with custom key: {customEncoded}");

        string customDecoded = customCipher.Decode(customEncoded);
        Console.WriteLine($"Decoded with custom key: {customDecoded}");

        Console.WriteLine("\n=================================================");

        Console.WriteLine("\nPlease enter your own key a-z only please:");
        string userKey = Console.ReadLine();
        SimpleCipher userCipher = new SimpleCipher(userKey);
        Console.WriteLine($"Your Key: {userKey}");
        Console.WriteLine("Please enter some text a-z only: ");
        string userPlaintext = Console.ReadLine();
        string userEncoded = userCipher.Encode(userPlaintext);
        Console.WriteLine($"Encoded with your key: {userEncoded}");
        string userDecoded = userCipher.Decode(userEncoded);
        Console.WriteLine($"Decoded with your key: {userDecoded}");

        Console.WriteLine("\n=================================================");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
        Environment.Exit(0);
    }
}
