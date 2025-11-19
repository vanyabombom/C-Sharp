using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

public class DictDemo
{
    private const String filename = "dictionary.json";
    private Dictionary<string, string> dictionary;

    public DictDemo()
    {
        dictionary = new()
        {
            { "Cat", "Кіт" },
            { "Car", "Авто" },
            { "Catch", "Ловити" }
        };
    }

    public void Run()
    {
        try
        {
            while (true)
            {
                Menu();
            }
        }
        catch
        {
        }
        finally
        {
            SaveDictionary();
        }
    }

    public void Menu()
    {
        ConsoleKeyInfo key;
        bool wrongChoice = false;

        do
        {
            Console.WriteLine("Словник");
            Console.WriteLine("1. Переклад слова з української до англійської");
            Console.WriteLine("2. Переклад слова з англійської до української");
            Console.WriteLine("0. Вихід з програми");

            key = Console.ReadKey();
            Console.WriteLine();

            wrongChoice = key.KeyChar < '0' || key.KeyChar > '2';
            if (wrongChoice)
                Console.WriteLine("Неправильний вибір");
        } while (wrongChoice);

        switch (key.KeyChar)
        {
            case '0':
                throw new Exception();

            case '1':
                Uk2En();
                break;

            case '2':
                En2Uk();
                break;

            default:
                Console.WriteLine("Неправильний варіант");
                break;
        }
    }

    private void Uk2En()
    {
        Console.Write("Введіть слово українською: ");
        String? word;
        do
        {
            word = Console.ReadLine()?.Trim();
        } while (String.IsNullOrEmpty(word));

        var trans = dictionary
            .Where(pair => pair.Value == word);
        if (trans.Count() == 0)
        {
            Console.WriteLine("Переклад не знайдено");
        }
        else
        {
            var pair = trans.First();
            Console.WriteLine("{0} == {1}", word, pair.Key);
        }
    }

    private void En2Uk()
    {
        Console.Write("Enter the English word: ");
        String? word;
        do
        {
            word = Console.ReadLine().Trim();
        } while (String.IsNullOrWhiteSpace(word));

        if (dictionary.ContainsKey(word))
        {
            Console.WriteLine("{0} -- {1}", word, dictionary[word]);
        }
        else
        {
            Console.WriteLine("Unknown word.");
        }
    }

    private void SaveDictionary()
    {
        File.WriteAllText(filename, JsonSerializer.Serialize(dictionary));
    }
}