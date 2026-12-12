# Pair C (GUI) notes

## Run it (Windows, from the repository root)
    dotnet run --project ContactUI

## What the GUI uses from the other pairs
- Contacts.fs: Contact, ContactBook (Map<int,Contact>), OpResult, emptyBook,
  addContact / editContact / deleteContact, each returning (OpResult, ContactBook)
- Search.fs: searchByName and searchByPhone (query, then book)
- Validation.fs: validate name phone email -> Result<unit, string list>
  (temporary; Pair B replaces it)

## GitHub (each of you commits from your own account)
Extract ContactUI.zip into the repository root first. Do not commit the zip.

Member 5:
    git checkout main
    git pull
    git checkout -b gui
    git add ContactUI/UI.fs ContactUI/Validation.fs
    git commit -m "Add contact form layout and event handlers"
    git push -u origin gui
    (open a pull request and merge it)
Member 6:
    git checkout main
    git pull
    git checkout -b gui-entry
    git add ContactUI/Program.fs ContactUI/ContactUI.fsproj
    git commit -m "Add GUI entry point and project file"
    git push -u origin gui-entry
    (open a pull request and merge it)
ContactUI builds once both pull requests are merged.

## Likely discussion questions
Q: Where is the data immutable if the screen changes?
A: The ContactBook Map is never modified. Each operation returns a new one, and the `book` ref
   is pointed at it.

Q: Where do you use first-class functions?
A: `withValidInput` receives addContact or (editContact id) as a value. `refresh` picks
   Search.searchByName or Search.searchByPhone and then calls it. Event handlers are lambdas.

Q: What is (editContact id)?
A: Partial application: it fixes the id and returns a function waiting for name, phone,
   email and book.

Q: Where is pattern matching?
A: `applyResult` matches Success / NotFound / Duplicate; validation matches Ok / Error;
   `withSelection` matches Some / None.

Q: Why is there a `refreshing` flag?
A: Refilling the table fires SelectionChanged. The flag makes the handler ignore that.

Q: Why does the file order in the .fsproj matter?
A: F# compiles top to bottom, so a file can only use what is declared above it.
