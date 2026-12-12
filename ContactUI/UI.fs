/// Pair C: form layout and event handlers.
module UI

open System
open System.Drawing
open System.Windows.Forms
open Contacts

// ---------- Small helpers that build controls ----------

let private makeButton (text: string) =
    new Button(Text = text, Width = 95, Height = 32, Margin = Padding(0, 0, 8, 0))

let private makeTextBox () =
    new TextBox(Anchor = (AnchorStyles.Left ||| AnchorStyles.Right))

let private makeLabel (text: string) =
    new Label(Text = text, AutoSize = true, Anchor = AnchorStyles.Left)

let private makeRow () =
    new FlowLayoutPanel(Dock = DockStyle.Top, AutoSize = true, WrapContents = false, Padding = Padding(10))

// ---------- The main window ----------

let createForm () : Form =
    let form =
        new Form(Text = "Contact Management System",
                 ClientSize = Size(720, 500),
                 MinimumSize = Size(600, 420),
                 StartPosition = FormStartPosition.CenterScreen,
                 Font = new Font("Segoe UI", 10.0f))

    // Input fields
    let nameBox = makeTextBox ()
    let phoneBox = makeTextBox ()
    let emailBox = makeTextBox ()

    let fields =
        new TableLayoutPanel(Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2,
                             Padding = Padding(10, 10, 10, 0))
    fields.ColumnStyles.Add(ColumnStyle(SizeType.AutoSize)) |> ignore
    fields.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
    [ "Name", nameBox; "Phone", phoneBox; "Email", emailBox ]
    |> List.iteri (fun row (caption, box) ->
        fields.Controls.Add(makeLabel caption, 0, row)
        fields.Controls.Add(box, 1, row))

    // Action buttons
    let addButton = makeButton "Add"
    let updateButton = makeButton "Update"
    let deleteButton = makeButton "Delete"
    let clearButton = makeButton "Clear"
    let buttons = makeRow ()
    buttons.Controls.AddRange([| addButton :> Control; updateButton; deleteButton; clearButton |])

    // Search bar
    let searchBox = new TextBox(Width = 250)
    let searchMode = new ComboBox(DropDownStyle = ComboBoxStyle.DropDownList, Width = 110)
    searchMode.Items.AddRange([| box "Name"; box "Phone" |])
    searchMode.SelectedIndex <- 0
    let searchBar = makeRow ()
    searchBar.Controls.AddRange(
        [| makeLabel "Search by" :> Control; searchMode; searchBox |])

    // Table of contacts
    let grid =
        new DataGridView(Dock = DockStyle.Fill,
                         ReadOnly = true,
                         AllowUserToAddRows = false,
                         AllowUserToDeleteRows = false,
                         AllowUserToResizeRows = false,
                         RowHeadersVisible = false,
                         MultiSelect = false,
                         SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                         AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                         BackgroundColor = SystemColors.Window)
    [ "Id", 15.0f; "Name", 35.0f; "Phone", 25.0f; "Email", 40.0f ]
    |> List.iter (fun (title, weight) ->
        let index = grid.Columns.Add(title, title)
        grid.Columns.[index].FillWeight <- weight)

    let status = new Label(Dock = DockStyle.Bottom, Height = 28, Padding = Padding(10, 4, 0, 0))

    // ---------- State ----------
    // The ContactBook (a Map) is immutable. These two references only point
    // to the current version of it and to the selected contact.
    let book = ref emptyBook
    let selected : int option ref = ref None
    let refreshing = ref false

    let showMessage (color: Color) (text: string) =
        status.ForeColor <- color
        status.Text <- text

    let clearInputs () =
        selected.Value <- None
        [ nameBox; phoneBox; emailBox ] |> List.iter (fun b -> b.Clear())
        grid.ClearSelection()

    // Redraws the table from the current book, applying the search filter.
    let refresh () =
        let query = searchBox.Text.Trim()
        let search =
            match searchMode.SelectedIndex with
            | 1 -> Search.searchByPhone
            | _ -> Search.searchByName
        // An empty query matches every name, so it shows all contacts.
        let visible =
            if query = "" then book.Value |> Map.toList |> List.map snd
            else search query book.Value

        refreshing.Value <- true
        grid.Rows.Clear()
        visible
        |> List.iter (fun c ->
            grid.Rows.Add([| box c.Id; box c.Name; box c.Phone; box c.Email |]) |> ignore)
        grid.ClearSelection()
        refreshing.Value <- false

    // Applies the (result, book) pair returned by add / edit / delete.
    let applyResult successText (result, newBook) =
        match result with
        | Success ->
            book.Value <- newBook
            clearInputs ()
            refresh ()
            showMessage Color.DarkGreen successText
        | NotFound ->
            showMessage Color.Firebrick "That contact no longer exists."
        | Duplicate ->
            showMessage Color.Firebrick "This phone number already belongs to another contact."

    // Validates the inputs, then passes the trimmed values to 'operation'.
    let withValidInput successText operation =
        let name = nameBox.Text.Trim()
        let phone = phoneBox.Text.Trim()
        let email = emailBox.Text.Trim()
        match Validation.validate name phone email with
        | Ok () -> operation name phone email book.Value |> applyResult successText
        | Error messages -> showMessage Color.Firebrick (String.concat " " messages)

    let withSelection action =
        match selected.Value with
        | Some id -> action id
        | None -> showMessage Color.Firebrick "Select a contact in the table first."

    // ---------- Event handlers ----------
    addButton.Click.Add(fun _ -> withValidInput "Contact added." addContact)

    updateButton.Click.Add(fun _ ->
        withSelection (fun id -> withValidInput "Contact updated." (editContact id)))

    deleteButton.Click.Add(fun _ ->
        withSelection (fun id ->
            let answer =
                MessageBox.Show("Delete the selected contact?", "Confirm delete",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            if answer = DialogResult.Yes then
                deleteContact id book.Value |> applyResult "Contact deleted."))

    clearButton.Click.Add(fun _ ->
        clearInputs ()
        showMessage Color.Black "")

    // Clicking a row copies that contact into the text boxes for editing.
    grid.SelectionChanged.Add(fun _ ->
        if not refreshing.Value && grid.SelectedRows.Count > 0 then
            let id = unbox<int> grid.SelectedRows.[0].Cells.[0].Value
            book.Value
            |> Map.tryFind id
            |> Option.iter (fun c ->
                selected.Value <- Some c.Id
                nameBox.Text <- c.Name
                phoneBox.Text <- c.Phone
                emailBox.Text <- c.Email))

    // Searching updates the table as the user types.
    let onSearchChanged () =
        clearInputs ()
        refresh ()

    searchBox.TextChanged.Add(fun _ -> onSearchChanged ())
    searchMode.SelectedIndexChanged.Add(fun _ -> onSearchChanged ())

    // Docked controls are laid out from the last one added to the first,
    // so the Fill control goes in first and the top-most panel goes in last.
    form.Controls.AddRange([| grid :> Control; searchBar; buttons; fields; status |])
    form.AcceptButton <- addButton
    form
