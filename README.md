# Contact Manager (F#)

A Windows Forms contact manager written in F# for the Functional Programming course. You can add, edit, delete and search contacts (name, phone, email).

## How to run (Windows, from the repository root)

    dotnet run --project ContactUI

To run the console tests for the logic, search and validation:

    dotnet run --project ContactCore

## Features
- Add, edit and delete contacts
- Search by name (case-insensitive, partial match) or by phone
- Input validation: no empty fields, phone digits only, email format check
- Duplicate phone numbers are rejected

## Project structure
- `ContactCore/Contacts.fs`: Contact record, ContactBook (Map), add / edit / delete
- `ContactCore/Search.fs`: searchByName, searchByPhone
- `ContactCore/Validation.fs`: validateNotEmpty, validatePhone, validateEmail, validate
- `ContactUI/`: the Windows Forms GUI (reuses the three files above)

## Functional programming concepts used
- **Immutable data:** the ContactBook Map is never modified; every operation returns a new one
- **Pattern matching:** on `Success | NotFound | Duplicate`, `Valid | Invalid` and `Ok | Error`
- **First-class functions:** the GUI passes `addContact` or `editContact id` as values; search picks its function at runtime
- **Pipelines and higher-order functions:** `|>`, `List.filter`, `List.tryPick`, `Seq.forall`

## Who did what
| Part | Files | Members |
|---|---|---|
| Pair A: core logic | `Contacts.fs` | Noureen , Kenzy |
| Pair B: search + validation | `Search.fs`, `Validation.fs` | Abdellrahman (validation), Osama |
| Pair C: GUI | `ContactUI/` | Youssef A , Youssef M |

## Known limitations
- Contacts are not saved when the app is closed
