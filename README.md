# Name Sorter

A simple console app that takes a list of names and sorts them properly - last name first, then by first names.

## What it does

This app reads names from a file, sorts them the right way (like a phone book), and shows you the results. It's smart enough to handle people with multiple first names and won't crash if some names are messed up.

## How to use it

Just run the app and tell it which file has your names:

```bash
dotnet run your-names-file.txt
```

For example:

```bash
dotnet run ./unsorted-names-list.txt
```

## What your input file should look like

Put one person's name on each line. Each person needs at least a first name and a last name:

**Good examples:**

```
John Smith
Jane Marie Doe
Michael David Robert Johnson
```

**Bad examples (these will be skipped):**

```
Smith          (missing first name)
               (empty line)
John           (missing last name)
```

## What happens when you run it

1. You'll see the sorted names printed on your screen
2. A file called `sorted-names-list.txt` gets created with the sorted names
3. If any names were invalid, they'll be saved to `invalid-names-list.txt` so you can check them

## How the sorting works

Think of it like organizing a phone book:

1. **First**: Sort by last name (A to Z)
2. **Then**: If last names are the same, sort by first names (A to Z)

It doesn't care about capital letters - "john smith" and "John Smith" are treated the same.

## What you need

- .NET 9.0 or newer installed on your computer
- A text file with names (one per line)
