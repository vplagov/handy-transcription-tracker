using System.Text.RegularExpressions;
using HandyTranscriptionTracker.Models;

namespace HandyTranscriptionTracker.Service;

public static class WordCountService
{
    public static List<LogEntity> CountWords(List<HistoryEntity> historyEntities)
    {
        return historyEntities
            .Select(entity =>
            {
                var wordCount = Regex.Count(entity.TranscribedText, @"\b[\w']+\b");
                return new LogEntity(entity.Id, entity.Timestamp, entity.TranscribedText, wordCount);
            }).ToList();
    }
}