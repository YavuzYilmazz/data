# Music Streaming Analyzer

This project analyzes music streaming logs to produce the distribution of distinct song play counts per user for a given date (e.g., 10/08/2016).

## How to Run

1. Make sure you have [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) installed.
2. Place the input file `exhibitA-input.csv` in the project root.
3. Run the following commands:

```sh
dotnet restore
dotnet run
```

## Output
- `output_distribution_20160810.csv`: CSV output of the distribution
- `output_distribution_20160810.txt`: Tab-delimited output

## Files
- `MusicStreamingAnalyzer.cs`: Main C# source code
- `MusicStreamingAnalyzer.csproj`: Project file
- `README.md`: This file

## Example
See the assignment description for input/output examples.
