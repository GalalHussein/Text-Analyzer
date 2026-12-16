# Text-Analyzer

A Windows desktop app written in F# that analyzes a piece of text and shows its statistics and most frequent words. You can type or paste text, or load a `.txt` file, then save the results as a report.

## Features

- **Load** a `.txt` file (UTF-8), or type and paste text directly
- **Summary statistics**
  - characters, with and without spaces
  - lines, words and unique words
  - sentences and paragraphs
  - average word length and average words per sentence
  - longest word
  - estimated reading time (at 200 words per minute)
- **Top N words** (1–100) with their count, percentage and a frequency bar
- **Ignore common words**: an optional filter that skips English stop words ("the", "and", "of", ...) and single letters when ranking top words
- **Save report**: writes the summary and the top-words table to a `.txt` file
- Handles Unicode letters and digits, words with apostrophes or hyphens (`don't`, `well-known`), and the Arabic question mark `؟` as a sentence end

## Project structure

| File | Purpose |
|------|---------|
| `Types.fs` | The `AnalysisResult` record that holds every statistic |
| `StopWords.fs` | The set of common English words the filter ignores |
| `Tokenizer.fs` | Splits text into words and counts sentences, paragraphs and lines |
| `Analysis.fs` | `analyze`: computes all statistics and the top-N word list |
| `report.fs` | Formats the summary and report text; loads and saves files |
| `Program.fs` | The Windows Forms user interface and entry point |

F# compiles files in order, so they must be listed in a project in this order:
`Types.fs`, `StopWords.fs`, `Tokenizer.fs`, `Analysis.fs`, `report.fs`, `Program.fs`.

## Requirements

- Windows (the interface uses Windows Forms)
- [.NET SDK](https://dotnet.microsoft.com/download) 6.0 or newer

## Build and run

The repository does not include a project file yet. Create `TextAnalyzer.fsproj` in the repository folder:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
  </PropertyGroup>

  <ItemGroup>
    <Compile Include="Types.fs" />
    <Compile Include="StopWords.fs" />
    <Compile Include="Tokenizer.fs" />
    <Compile Include="Analysis.fs" />
    <Compile Include="report.fs" />
    <Compile Include="Program.fs" />
  </ItemGroup>

</Project>
```

Change `net8.0-windows` to match your installed SDK if needed (for example `net6.0-windows`). Then run:

```bash
dotnet run
```

## Usage

1. Click **Load .txt file**, or type or paste text into the left panel.
2. Set **Top N** and choose whether to **Ignore common words**.
3. Click **Analyze**. The summary appears at the top right and the top words below it.
4. Click **Save report** to save the results as a text file.
5. Click **Clear** to start again.

### Report format

A saved report looks like this (the numbers are only an example):

```
===== Summary =====
Characters (with spaces) : 1234
Characters (no spaces)   : 1010
Lines                    : 12
Words                    : 210
Unique words             : 130
Sentences                : 14
Paragraphs               : 3
Avg word length          : 4.81
Avg words / sentence     : 15.00
Longest word             : understanding
Reading time (min)       : 1.1

===== Top words =====
 1. text                     9  (4.3%)
 2. words                    7  (3.3%)
```
