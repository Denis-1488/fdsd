
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    static string[] words = { "cat", "dog", "apple", "table", "ukraine" };
    static string secretWord;
    static char[] opened;
    static int attempts = 6;

    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();
        Console.WriteLine("Сервер запущен...");

        var client = server.AcceptTcpClient();
        Console.WriteLine("Клиент подключен!");

        var stream = client.GetStream();

        StartGame();

        while (true)
        {
            byte[] buffer = new byte[1024];
            int bytes = stream.Read(buffer, 0, buffer.Length);

            string letter = Encoding.UTF8.GetString(buffer, 0, bytes).ToLower();

            if (string.IsNullOrWhiteSpace(letter)) continue;

            ProcessLetter(letter[0]);

            string response = GetGameState();
            byte[] data = Encoding.UTF8.GetBytes(response);
            stream.Write(data, 0, data.Length);

            if (IsWin() || attempts <= 0)
                break;
        }

        string final = IsWin() ? "Ви виграли!" : $"Програли! Слово було: {secretWord}";
        byte[] finalData = Encoding.UTF8.GetBytes(final);
        stream.Write(finalData, 0, finalData.Length);

        client.Close();
        server.Stop();
    }

    static void StartGame()
    {
        Random rnd = new Random();
        secretWord = words[rnd.Next(words.Length)];
        opened = new string('_', secretWord.Length).ToCharArray();
        attempts = 6;

        Console.WriteLine($"Слово: {secretWord}");
    }

    static void ProcessLetter(char letter)
    {
        bool found = false;

        for (int i = 0; i < secretWord.Length; i++)
        {
            if (secretWord[i] == letter)
            {
                opened[i] = letter;
                found = true;
            }
        }

        if (!found)
            attempts--;
    }

    static string GetGameState()
    {
        return $"{string.Join(" ", opened)}|Спроби: {attempts}";
    }

    static bool IsWin()
    {
        return !new string(opened).Contains('_');
    }
}