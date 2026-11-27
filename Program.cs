using System;

interface ICipher
{
    string encode(string text);
    string decode(string text);
}

class ACipher : ICipher
{
    public string encode(string text)
    {
        string result = "";

        foreach (char c in text)
        {
            if (c >= 'А' && c <= 'Я')
                result += (char)('А' + (c - 'А' + 1) % 32);
            else if (c >= 'а' && c <= 'я')
                result += (char)('а' + (c - 'а' + 1) % 32);
            else if (c >= 'A' && c <= 'Z')
                result += (char)('A' + (c - 'A' + 1) % 26);
            else if (c >= 'a' && c <= 'z')
                result += (char)('a' + (c - 'a' + 1) % 26);
            else
                result += c;
        }

        return result;
    }

    public string decode(string text)
    {
        string result = "";

        foreach (char c in text)
        {
            if (c >= 'А' && c <= 'Я')
                result += (char)('А' + (c - 'А' + 31) % 32);
            else if (c >= 'а' && c <= 'я')
                result += (char)('а' + (c - 'а' + 31) % 32);
            else if (c >= 'A' && c <= 'Z')
                result += (char)('A' + (c - 'A' + 25) % 26);
            else if (c >= 'a' && c <= 'z')
                result += (char)('a' + (c - 'a' + 25) % 26);
            else
                result += c;
        }

        return result;
    }
}

class BCipher : ICipher
{
    public string encode(string text)
    {
        string result = "";

        foreach (char c in text)
        {
            if (c >= 'А' && c <= 'Я')
                result += (char)('Я' - (c - 'А'));
            else if (c >= 'а' && c <= 'я')
                result += (char)('я' - (c - 'а'));
            else if (c >= 'A' && c <= 'Z')
                result += (char)('Z' - (c - 'A'));
            else if (c >= 'a' && c <= 'z')
                result += (char)('z' - (c - 'a'));
            else
                result += c;
        }

        return result;
    }

    public string decode(string text)
    {
        return encode(text);
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Введите строку: ");
        string text = Console.ReadLine();

        ICipher a = new ACipher();
        ICipher b = new BCipher();

        string encryptedA = a.encode(text);
        string encryptedB = b.encode(text);

        Console.WriteLine("\nШифр A:");
        Console.WriteLine("Зашифрованная строка: " + encryptedA);
        Console.WriteLine("Расшифрованная строка: " + a.decode(encryptedA));

        Console.WriteLine("\nШифр B:");
        Console.WriteLine("Зашифрованная строка: " + encryptedB);
        Console.WriteLine("Расшифрованная строка: " + b.decode(encryptedB));
    }
}
