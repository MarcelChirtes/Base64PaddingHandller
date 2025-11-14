# Base64 Utility Project

A lightweight, zero-dependency C# library that provides safe and predictable Base64 padding handling, strict validation, and high-performance span-based operations — complete with a full xUnit test suite and BenchmarkDotNet performance tests.

---

## ✨ Features

### ✔ Intelligent Padding Handling
- `TrimPadding` removes Base64 padding (`=` / `==`) **only** if the string contains a valid Base64 alphabet.
- `TryRefill` restores proper Base64 padding based on length mod 4.
- Non-Base64 input is returned **untouched**.

### ✔ Span-Optimized Version
The `Base64HandlerSpan` API uses:

- `ReadOnlySpan<char>`
- zero allocations
- fast table-lookup validation

Perfect for hot code paths.

### ✔ Strict Regex Validator
Strongly enforces Base64 correctness:
- Only valid characters  
- Correct 4-character groupings  
- Padding rules (`==` or `=` only in final block)

---

![Tests](https://github.com/MarcelChirtes/Base64PaddingHandller/actions/workflows/tests.yml/badge.svg)