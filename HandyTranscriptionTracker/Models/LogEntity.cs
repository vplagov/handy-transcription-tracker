namespace HandyTranscriptionTracker.Models;

public record LogEntity(int Id, int Timestamp, string RawText, int WordCount);