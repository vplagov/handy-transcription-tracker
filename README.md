# Handy Transcription Tracker

A lightweight .NET console application that tracks speech-to-text transcriptions and monitors word count statistics 
over time.

## Overview

This application reads transcription data from the Handy voice recording application's SQLite database and maintains 
a separate tracking database that logs word counts and statistics. It processes new transcriptions incrementally and 
can be scheduled to run automatically at regular intervals.

## How It Works

1. **Initialize Database** - Creates the tracking database schema if it doesn't exist
2. **Read Latest Entry** - Queries the tracking database to find the last processed transcription
3. **Fetch New Transcriptions** - Reads new transcriptions from Handy's database
4. **Count Words** - Analyzes text to count words (handles contractions like "don't", "it's", etc.)
5. **Save Results** - Stores word count statistics in the tracking database

## Building & Deployment

### Build Release Executable

```powershell
dotnet publish -c Release -r win-x64 --self-contained false
```

The executable will be created at:
```
.\HandyTranscriptionTracker\bin\Release\net10.0\win-x64\publish\HandyTranscriptionTracker.exe
```

## License

MIT License

Copyright (c) 2026

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.


