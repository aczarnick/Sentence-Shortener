# Sentence Shortener

In the programming language of your choice, write a program that parses a sentence and replaces each word with 
the following: first letter, number of distinct characters between first and last character, and last letter. 
For example, Smooth would become S3h. Words are separated by spaces or non-alphabetic characters,
and these separators should be maintained in their original form and location in the answer. A few of the
things we will be looking at are accuracy, efficiency, solution completeness.

## Running

You can run the shortener via the main console project which will run a few examples.
```pwsh
 dotnet run --project .\SentenceShortener\SentenceShortener.csproj
 ```

You can run the tests via
```pwsh
dotnet test
```

And finally running the benchmarks

```pwsh
dotnet run --project .\SentenceShortener.Benchmarks\SentenceShortener.Benchmarks.csproj --configuration Release
```

## Benchmarks

| Method  | Sentences            | Mean        | Error     | StdDev    | Gen0   | Allocated |
|-------- |--------------------- |------------:|----------:|----------:|-------:|----------:|
| Shorten | An ac(...)mber! [70] |   305.17 ns |  5.911 ns |  5.240 ns | 0.0339 |     448 B |
| Shorten | Awor(...)long [1083] | 3,915.07 ns | 25.984 ns | 24.306 ns | 0.0992 |    1344 B |
| Shorten | smooth               |    37.44 ns |  0.755 ns |  0.706 ns | 0.0153 |     200 B |