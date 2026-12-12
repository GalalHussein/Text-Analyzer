module FileIO

open System.IO
open System.Text

// ---------------------------------------------------------------
// File handling (System.IO)
// ---------------------------------------------------------------
let loadFile (path: string) : string = File.ReadAllText(path, Encoding.UTF8)

let saveFile (path: string) (content: string) : unit =
    File.WriteAllText(path, content, Encoding.UTF8)