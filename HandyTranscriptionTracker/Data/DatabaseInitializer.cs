using Microsoft.Data.Sqlite;

namespace HandyTranscriptionTracker.Data;

public static class DatabaseInitializer
{
    private static readonly string DirectoryPath =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "HandyTranscriptionLog");

    private static readonly string TranscriptionLogDbPath = Path.Combine(DirectoryPath, "transcription_log.db");

    public static void InitializeTransactionLogDatabase()
    {
        const string sql = """
                           CREATE TABLE transcription_log(
                             id INTEGER PRIMARY KEY,
                             timestamp INTEGER NOT NULL,
                             raw_text TEXT NOT NULL,
                             word_count INTEGER NOT NULL);
                           """;

        if (!File.Exists(TranscriptionLogDbPath))
        {
            if (!Directory.Exists(DirectoryPath))
            {
                Directory.CreateDirectory(DirectoryPath);
            }

            using var connection = new SqliteConnection($"Data Source={TranscriptionLogDbPath}");
            connection.Open();

            using var command = new SqliteCommand(sql, connection);
            command.ExecuteNonQuery();

            Console.WriteLine("Transcription log DB created successfully.");
        }
        else
        {
            Console.WriteLine("Transcription log DB already exists.");
        }
    }
}