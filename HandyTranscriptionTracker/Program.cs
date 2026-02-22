// See https://aka.ms/new-console-template for more information

using HandyTranscriptionTracker.Data;
using HandyTranscriptionTracker.Service;

DatabaseInitializer.InitializeTransactionLogDatabase();

var latestTranscriptionLogId = TranscriptionLogRepository.GetLatestTranscriptionLogId();

var historyEntities = SourceDatabaseReader.ReadTranscriptionDatabase(latestTranscriptionLogId);
var logEntities = WordCountService.CountWords(historyEntities);

TranscriptionLogRepository.SaveLogEntities(logEntities);