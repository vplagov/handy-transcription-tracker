using HandyTranscriptionTracker.Models;
using Microsoft.Data.Sqlite;

namespace HandyTranscriptionTracker.Data;

public static class SourceDatabaseReader
{
    private static readonly string AppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
    private static readonly string DbPath = Path.Combine(AppDataPath, "com.pais.handy", "history.db");

    public static List<HistoryEntity> ReadTranscriptionDatabase(int latestTranscriptionLogId)
    {
        using var connection = new SqliteConnection($"Data Source={DbPath}");
        connection.Open();
        
        const string sql = "SELECT * FROM transcription_history WHERE id > $latestTranscriptionLogId";

        using var command = new SqliteCommand(sql, connection);
        var idParameter = command.CreateParameter();
        idParameter.ParameterName = "$latestTranscriptionLogId";
        idParameter.Value = latestTranscriptionLogId;
        command.Parameters.Add(idParameter);
        using var reader = command.ExecuteReader();

        List<HistoryEntity> history = [];
        
        while (reader.Read())
        {
            var id = reader.GetInt32(0);
            var timestamp = reader.GetInt32(2);
            var text = reader.GetString(5);
            
            history.Add(new HistoryEntity(id, timestamp, text));
        }

        return history;
    }
}