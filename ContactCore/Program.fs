open Contacts
open Validation

let (r1, book1) = addContact "Ahmed" "01001234567" "ahmed@mail.com" emptyBook
let (r2, book2) = addContact "Sara" "01112223333" "sara@mail.com" book1
let (r3, book3) = addContact "Ahmed Copy" "01001234567" "copy@mail.com" book2

printfn "%A" r1
printfn "%A" r2
printfn "%A" r3
printfn "Contacts in book: %d" (Map.count book3)

let (r4, book4) = deleteContact 2 book3
let (r5, book5) = deleteContact 99 book4
let (r6, book6) = addContact "Omar" "01234567890" "omar@mail.com" book5

printfn "%A" r4
printfn "%A" r5
printfn "%A" r6
printfn "%A" (Map.keys book6 |> Seq.toList)

let (r7, book7) = editContact 1 "Ahmed Ali" "01001234567" "ali@mail.com" book6
let (r8, book8) = editContact 1 "Ahmed" "01234567890" "ahmed@mail.com" book7
let (r9, book9) = editContact 50 "Ghost" "000" "g@mail.com" book8

printfn "%A" r7
printfn "%A" r8
printfn "%A" r9
printfn "%A" (Map.find 1 book9)
printfn "--- Pair B: validation tests ---"
printfn "%A" (validateNotEmpty "Name" "Ahmed")
printfn "%A" (validateNotEmpty "Name" "")
printfn "%A" (validateNotEmpty "Phone" "   ")
printfn "--- Pair B: full validation tests ---"
printfn "%A" (validatePhone "01001234567")
printfn "%A" (validatePhone "0100abc")
printfn "%A" (validateEmail "ahmed@mail.com")
printfn "%A" (validateEmail "ahmed@mail")
printfn "%A" (validateEmail "@mail.com")
printfn "%A" (validate "Ahmed" "01001234567" "a@b.com")
printfn "%A" (validate "" "12ab" "bad")