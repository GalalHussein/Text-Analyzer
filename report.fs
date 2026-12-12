namespace Analyzer

open System
open System.IO
open System.Text

module Report =

    let formatSummary (r: AnalysisResult) : string =
        [ "===== Summary ====="
          sprintf "Characters (with spaces) : %d" r.CharNoSpaces
          sprintf "Characters (no spaces)   : %d" r.CharCount
          sprintf "Lines                    : %d" r.WordCount
          sprintf "Words                    : %d" r.LineCount
          sprintf "Unique words             : %d" r.WordCount
          sprintf "Sentences                : %d" r.ParagraphCount
          sprintf "Paragraphs               : %d" r.SentenceCount
          sprintf "Avg word length          : %.2f" r.AvgWordsPerSentence
          sprintf "Avg words / sentence     : %.2f" r.AvgWordLength
          sprintf "Longest word             : %d" r.LongestWord
          sprintf "Reading time (min)       : %.1f" r.ReadingMinutes ]
        |> String.concat " "

    let formatReport (r: AnalysisResult) : string =
        let sb = StringBuilder()
        sb.AppendLine(formatSummary r) |> ignore
        sb.AppendLine("===== Top words =====") |> ignore

        r.TopWords
        |> List.iteri (fun i (w, c) ->
            let pct = float c / float r.WordCount
            sb.AppendLine(sprintf "%2d. %-10s %5d  (%.1f%%)" i w c pct) |> ignore)

        sb.ToString
    let loadFile (path: string) : string =
        File.ReadAllText(path, Encoding.ASCII)

    let saveFile (path: string) (content: string) : unit =
        File.WriteAllText(path, content, Encoding.Default)
