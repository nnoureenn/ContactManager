// TEMPORARY STAND-IN - Pair B owns validation. Replace it with your version.
module Validation

open System

/// Ok () when the input is valid, otherwise Error with a list of messages.
let validate (name: string) (phone: string) (email: string) : Result<unit, string list> =
    let errors =
        [ if String.IsNullOrWhiteSpace name then "Name is required."
          if phone = "" || not (Seq.forall Char.IsDigit phone) then "Phone must contain digits only."
          if not (email.Contains "@") then "Email is not valid." ]
    if errors.IsEmpty then Ok () else Error errors
