# Enums

Library settings rather than game data. Contains `GameLanguage.cs`, which `SharlayanConfiguration` uses to choose the language of localised names.

- Enums for values read from the game belong in `Core/Enums/`.
- Chinese and Korean exist for compatibility, but the global game data doesn't include those languages. `LocalizationHelper` handles the fallback.
