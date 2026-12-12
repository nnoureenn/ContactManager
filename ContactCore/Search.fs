module Search

open System
open Contacts

let searchByName (query: string) (book: ContactBook) : Contact list =
    book
    |> Map.toList
    |> List.map snd
    |> List.filter (fun c ->
        c.Name.Contains(query, StringComparison.OrdinalIgnoreCase))

let searchByPhone (query: string) (book: ContactBook) : Contact list =
    book
    |> Map.toList
    |> List.map snd
    |> List.filter (fun c -> c.Phone.Contains(query.Trim())) 
      
let formatContact (c: Contact) : string =
    sprintf "#%d | %s | %s | %s" c.Id c.Name c.Phone c.Email     