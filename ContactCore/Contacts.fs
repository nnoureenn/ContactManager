module Contacts

type Contact =
    { Id: int
      Name: string
      Phone: string
      Email: string }

type OpResult =
    | Success
    | NotFound
    | Duplicate

type ContactBook = Map<int, Contact>

let emptyBook : ContactBook = Map.empty

let nextId (book: ContactBook) : int =
    if Map.isEmpty book then 1
    else (Map.keys book |> Seq.max) + 1

let addContact (name: string) (phone: string) (email: string) (book: ContactBook) : OpResult * ContactBook =
    let isDuplicate =
        book |> Map.exists (fun _ c -> c.Phone = phone)

    if isDuplicate then
        (Duplicate, book)
    else
        let contact = { Id = nextId book; Name = name; Phone = phone; Email = email }
        (Success, Map.add contact.Id contact book)   

let deleteContact (id: int) (book: ContactBook) : OpResult * ContactBook =
    if Map.containsKey id book then
        (Success, Map.remove id book)
    else
        (NotFound, book)        

let editContact (id: int) (name: string) (phone: string) (email: string) (book: ContactBook) : OpResult * ContactBook =
    match Map.tryFind id book with
    | None -> (NotFound, book)
    | Some old ->
        let phoneUsedByOther =
            book |> Map.exists (fun otherId c -> otherId <> id && c.Phone = phone)

        if phoneUsedByOther then
            (Duplicate, book)
        else
            let updated = { old with Name = name; Phone = phone; Email = email }
            (Success, Map.add id updated book)         