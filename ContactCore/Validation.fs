module Validation

open System

type ValidationResult =
    | Valid
    | Invalid of string

let validateNotEmpty (fieldName: string) (value: string) : ValidationResult =
    if String.IsNullOrWhiteSpace value then
        Invalid (sprintf "%s cannot be empty" fieldName)
    else
        Valid

let validatePhone (value: string) : ValidationResult =
    // ASCII digits only. An empty value passes here; validateNotEmpty catches that.
    if Seq.forall (fun c -> c >= '0' && c <= '9') value then Valid
    else Invalid "Phone must contain digits only"

let validateEmail (value: string) : ValidationResult =
    let parts = value.Split('@')
    let isValid =
        parts.Length = 2
        && parts.[0] <> ""
        && parts.[1].Contains(".")
        && not (parts.[1].StartsWith("."))
        && not (parts.[1].EndsWith("."))
        && not (value.Contains(" "))
    if isValid then Valid
    else Invalid "Email format is not valid (example: name@mail.com)"

// Returns the message of the first check that failed, if any.
let private firstInvalid (results: ValidationResult list) : string option =
    results |> List.tryPick (function Invalid msg -> Some msg | Valid -> None)

// The function the GUI calls: Ok () or Error with a list of messages.
let validate (name: string) (phone: string) (email: string) : Result<unit, string list> =
    let errors =
        [ firstInvalid [ validateNotEmpty "Name" name ]
          firstInvalid [ validateNotEmpty "Phone" phone; validatePhone phone ]
          firstInvalid [ validateNotEmpty "Email" email; validateEmail email ] ]
        |> List.choose id
    if List.isEmpty errors then Ok () else Error errors