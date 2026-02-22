using HandyTranscriptionTracker.Models;
using Microsoft.Data.Sqlite;

namespace HandyTranscriptionTracker.Data;

public static class TranscriptionLogRepository
{
    private static readonly string DirectoryPath =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "HandyTranscriptionLog");

    private static readonly string TranscriptionLogDbPath = Path.Combine(DirectoryPath, "transcription_log.db");

    public static int GetLatestTranscriptionLogId()
    {
        using var connection = new SqliteConnection($"Data Source={TranscriptionLogDbPath}");
        connection.Open();

        const string sql = "SELECT id FROM transcription_log ORDER BY id DESC LIMIT 1;";
        
        using var command = new SqliteCommand(sql, connection);
        using var reader = command.ExecuteReader();
        
        return reader.Read() ? reader.GetInt32(0) : 0;
    }

    public static void SaveLogEntities(List<LogEntity> logEntities)
    {
        using var connection = new SqliteConnection($"Data Source={TranscriptionLogDbPath}");
        connection.Open();

        using var transaction = connection.BeginTransaction();
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
                              INSERT INTO transcription_log (id, timestamp, raw_text, word_count) 
                              VALUES ($id, $timestamp, $raw_text, $word_count)
                              """;

        var idParameter = command.CreateParameter();
        idParameter.ParameterName = "$id";
        var timestampParameter = command.CreateParameter();
        timestampParameter.ParameterName = "$timestamp";
        var rawTextParameter = command.CreateParameter();
        rawTextParameter.ParameterName = "$raw_text";
        var wordCountParameter = command.CreateParameter();
        wordCountParameter.ParameterName = "$word_count";
            
            
        command.Parameters.AddRange([idParameter,  timestampParameter, rawTextParameter, wordCountParameter]);

        foreach (var logEntity in logEntities)
        {
            idParameter.Value = logEntity.Id;
            timestampParameter.Value = logEntity.Timestamp;
            rawTextParameter.Value = logEntity.RawText;
            wordCountParameter.Value = logEntity.WordCount;
                
            command.ExecuteNonQuery();
        }

        transaction.Commit();
    }
}