module Program

open System
open System.Windows.Forms
open Analyzer
let buildForm () =

    // Main Window
    let form = new Form(
        Text = "Text Analyzer",
        Width = 900,
        Height = 650,
        StartPosition = FormStartPosition.CenterScreen
    )

    // Toolbar
    let toolbar = new FlowLayoutPanel(
        Dock = DockStyle.Top,
        Height = 45
    )

    let btnLoad = new Button(Text = "Load File", AutoSize = true)
    let btnAnalyze = new Button(Text = "Analyze", AutoSize = true)

    toolbar.Controls.AddRange(
        [| btnLoad :> Control
           btnAnalyze :> Control |]
    )

    // Input TextBox
    let txt = new TextBox(
        Multiline = true,
        Dock = DockStyle.Fill,
        ScrollBars = ScrollBars.Vertical,
        AcceptsReturn = true
    )

    // Results TextBox
    let output = new TextBox(
        Multiline = true,
        ReadOnly = true,
        Dock = DockStyle.Fill,
        ScrollBars = ScrollBars.Vertical
    )

    // Layout
    let split = new SplitContainer(
        Dock = DockStyle.Fill,
        Orientation = Orientation.Horizontal
    )

    split.Panel1.Controls.Add(txt)
    split.Panel2.Controls.Add(output)

    form.Controls.Add(split)
    form.Controls.Add(toolbar)

    // Analyze Function
    let runAnalysis () =

        let result = analyze txt.Text 10 false

        let topWords =
            result.TopWords
            |> List.mapi (fun i (word, count) ->
                sprintf "%d. %s - %d" (i + 1) word count
            )
            |> String.concat "\r\n"

        output.Text <-
            formatSummary result
            + "\r\n\r\nMost Frequent Words:\r\n"
            + topWords

    // Analyze Button
    btnAnalyze.Click.Add(fun _ ->
        runAnalysis ()
    )

    // Load Button
    btnLoad.Click.Add(fun _ ->

        use dlg = new OpenFileDialog(
            Filter = "Text files (*.txt)|*.txt"
        )

        if dlg.ShowDialog() = DialogResult.OK then
            try
                txt.Text <- loadFile dlg.FileName
            with ex ->
                MessageBox.Show(ex.Message, "Error") |> ignore
    )

    form


[<EntryPoint; STAThread>]
let main _ =

    Application.EnableVisualStyles()
    Application.Run(buildForm ())

    0
