# Extensions

Small extension methods. Contains `StringExtensions.cs`, whose `FromHex` is used by `ChatCleaner` to decode player names embedded in chat.

- The input includes other players' names, so treat it as untrusted. `FromHex` returns an empty string for bad input, and its cache is capped.
- `StringExtensions` is public, so changes affect consumers.
- Only add methods that are general purpose. Anything specific to one reader belongs in `Utilities/`.
