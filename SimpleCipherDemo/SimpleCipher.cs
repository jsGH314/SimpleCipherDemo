using System.Text;
using System.Linq;
using System;

/// <summary>
/// Implements a simple substitution cipher using a repeating key.
/// Provides methods to encode and decode lowercase alphabetic strings.
/// </summary>
public class SimpleCipher
{
    private static readonly Random _random = new Random();

    /// <summary>
    /// Initializes a new instance of <see cref="SimpleCipher"/> with a randomly generated key of length 100.
    /// </summary>
    public SimpleCipher() : this(GenerateRandomKey()) { }

    /// <summary>
    /// Initializes a new instance of <see cref="SimpleCipher"/> with the specified key.
    /// </summary>
    /// <param name="key">The key to use for encoding and decoding.</param>
    public SimpleCipher(string key) => Key = key ?? throw new ArgumentNullException(nameof(key));


    /// <summary>
    /// Gets the key used for encoding and decoding.
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// Encodes the specified plaintext using the cipher's key.
    /// Only lowercase alphabetic characters are supported.
    /// </summary>
    /// <param name="plaintext">The text to encode.</param>
    /// <returns>The encoded ciphertext.</returns>
    public string Encode(string plaintext) =>
        Shift(plaintext, (p, k) => (p + k) % 26);

    /// <summary>
    /// Decodes the specified ciphertext using the cipher's key.
    /// Only lowercase alphabetic characters are supported.
    /// </summary>
    /// <param name="ciphertext">The text to decode.</param>
    /// <returns>The decoded plaintext.</returns>
    public string Decode(string ciphertext) =>
        Shift(ciphertext, (c, k) => (c - k + 26) % 26);

    /// <summary>
    /// Shifts each character in the input text by the corresponding character in the key,
    /// using the provided shifting function.
    /// </summary>
    /// <param name="text">The input text to shift.</param>
    /// <param name="shiftFunc">A function that determines how to shift each character.</param>
    /// <returns>The shifted text.</returns>
    private string Shift(string text, Func<int, int, int> shiftFunc) =>
        new string(text.Select((ch, i) =>
        {
            int textIndex = ch - 'a';
            int keyIndex = Key[i % Key.Length] - 'a';
            int shifted = shiftFunc(textIndex, keyIndex);
            return (char)('a' + shifted);
        }).ToArray());

    /// <summary>
    /// Generates a random key consisting of lowercase alphabetic characters.
    /// </summary>
    /// <param name="length">The length of the key to generate. Default is 100.</param>
    /// <returns>A random key string.</returns>
    public static string GenerateRandomKey(int length = 100) =>
        new string(Enumerable.Range(0, length)
            .Select(_ => (char)('a' + _random.Next(26)))
            .ToArray());



    ///FIRST ITERATION OF THE CODE - WITHOUT LINQ

    /*public string Encode(string plaintext)
    {
        StringBuilder encoded = new StringBuilder();
        
        for (int i = 0; i < plaintext.Length; i++)
        {
            int plaintextCharIndex = plaintext[i] - 'a';
            int keyCharIndex = Key[i % Key.Length] - 'a';

            int shiftedIndex = (plaintextCharIndex + keyCharIndex) % 26;
            encoded.Append((char)('a' + shiftedIndex));
        }
        return encoded.ToString();
    }*/

    /*public string Decode(string ciphertext)
    {
        StringBuilder decoded = new StringBuilder();
        
        for (int i = 0; i < ciphertext.Length; i++)
        {
            int ciphertextCharIndex = ciphertext[i] - 'a';
            int keyCharIndex = Key[i % Key.Length] - 'a';

            // Use the formula (a - b + 26) % 26 to handle negative results correctly
            int shiftedIndex = (ciphertextCharIndex - keyCharIndex + 26) % 26;
            decoded.Append((char)('a' + shiftedIndex));
        }
        return decoded.ToString();
    }*/

    /*public static string GenerateRandomKey()
    {
        Random random = new Random();
        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < 100; i++)
        {
            sb.Append((char)('a' + random.Next(0, 26)));
        }

        return sb.ToString();
    }*/
}
