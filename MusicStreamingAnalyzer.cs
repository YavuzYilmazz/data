using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;

namespace MusicStreamingAnalyzer
{
    public class PlayRecord
    {
        public string PlayId { get; set; }
        public string SongId { get; set; }
        public string ClientId { get; set; }
        public DateTime PlayTimestamp { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputFile = "exhibitA-input.csv";
                DateTime targetDate = new DateTime(2016, 8, 10);
                
                Console.WriteLine("Music Streaming Data Analyzer");
                Console.WriteLine("=============================");
                Console.WriteLine($"Analyzing data for date: {targetDate:dd/MM/yyyy}");
                Console.WriteLine();

                // Read and parse the data
                var records = ReadPlayRecords(inputFile);
                Console.WriteLine($"Total records loaded: {records.Count:N0}");

                // Filter records for target date (August 10, 2016)
                var targetDateRecords = FilterRecordsByDate(records, targetDate);
                Console.WriteLine($"Records for {targetDate:dd/MM/yyyy}: {targetDateRecords.Count:N0}");

                // Calculate distinct songs per client
                var distinctSongsPerClient = CalculateDistinctSongsPerClient(targetDateRecords);
                
                // Calculate distribution
                var distribution = CalculateDistribution(distinctSongsPerClient);
                
                // Display results
                DisplayResults(distribution, targetDate);
                
                // Save results to file
                SaveResults(distribution, targetDate);
                
                Console.WriteLine("\nAnalysis completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static List<PlayRecord> ReadPlayRecords(string filePath)
        {
            var records = new List<PlayRecord>();
            
            Console.WriteLine("Reading input file...");
            using (var reader = new StreamReader(filePath))
            {
                // Skip header line
                reader.ReadLine();
                
                string line;
                int lineNumber = 1;
                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;
                    try
                    {
                        var parts = line.Split('\t');
                        if (parts.Length >= 4)
                        {
                            var record = new PlayRecord
                            {
                                PlayId = parts[0].Trim(),
                                SongId = parts[1].Trim(),
                                ClientId = parts[2].Trim(),
                                PlayTimestamp = ParseTimestamp(parts[3].Trim())
                            };
                            records.Add(record);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Warning: Error parsing line {lineNumber}: {ex.Message}");
                    }
                    
                    // Progress indicator for large files
                    if (lineNumber % 100000 == 0)
                    {
                        Console.WriteLine($"Processed {lineNumber:N0} lines...");
                    }
                }
            }
            
            return records;
        }

        static DateTime ParseTimestamp(string timestamp)
        {
            // Try different date formats
            string[] formats = {
                "dd/MM/yyyy HH:mm:ss",
                "dd/MM/yyyy H:mm:ss",
                "dd/MM/yyyy",
                "d/MM/yyyy HH:mm:ss",
                "d/MM/yyyy H:mm:ss",
                "d/MM/yyyy"
            };

            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(timestamp, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
            }

            throw new FormatException($"Unable to parse timestamp: {timestamp}");
        }

        static List<PlayRecord> FilterRecordsByDate(List<PlayRecord> records, DateTime targetDate)
        {
            return records.Where(r => r.PlayTimestamp.Date == targetDate.Date).ToList();
        }

        static Dictionary<string, int> CalculateDistinctSongsPerClient(List<PlayRecord> records)
        {
            Console.WriteLine("Calculating distinct songs per client...");
            
            return records
                .GroupBy(r => r.ClientId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(r => r.SongId).Distinct().Count()
                );
        }

        static Dictionary<int, int> CalculateDistribution(Dictionary<string, int> distinctSongsPerClient)
        {
            Console.WriteLine("Calculating distribution...");
            
            return distinctSongsPerClient.Values
                .GroupBy(count => count)
                .ToDictionary(
                    g => g.Key,           // DISTINCT_PLAY_COUNT
                    g => g.Count()        // CLIENT_COUNT
                )
                .OrderBy(kvp => kvp.Key)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        static void DisplayResults(Dictionary<int, int> distribution, DateTime targetDate)
        {
            Console.WriteLine();
            Console.WriteLine($"Distribution of distinct song play counts per user on {targetDate:dd/MM/yyyy}:");
            Console.WriteLine("================================================================");
            Console.WriteLine("DISTINCT_PLAY_COUNT\tCLIENT_COUNT");
            Console.WriteLine("-------------------\t------------");
            
            foreach (var kvp in distribution.OrderBy(x => x.Key))
            {
                Console.WriteLine($"{kvp.Key}\t\t\t{kvp.Value}");
            }
            
            Console.WriteLine();
            Console.WriteLine("Summary:");
            Console.WriteLine($"- Total unique clients on {targetDate:dd/MM/yyyy}: {distribution.Values.Sum()}");
            Console.WriteLine($"- Distribution categories: {distribution.Count}");
        }

        static void SaveResults(Dictionary<int, int> distribution, DateTime targetDate)
        {
            string outputFile = $"output_distribution_{targetDate:yyyyMMdd}.csv";
            
            Console.WriteLine($"\nSaving results to: {outputFile}");
            
            using (var writer = new StreamWriter(outputFile))
            {
                writer.WriteLine("DISTINCT_PLAY_COUNT,CLIENT_COUNT");
                foreach (var kvp in distribution.OrderBy(x => x.Key))
                {
                    writer.WriteLine($"{kvp.Key},{kvp.Value}");
                }
            }
            
            // Also save as tab-delimited
            string outputFileTab = $"output_distribution_{targetDate:yyyyMMdd}.txt";
            using (var writer = new StreamWriter(outputFileTab))
            {
                writer.WriteLine("DISTINCT_PLAY_COUNT\tCLIENT_COUNT");
                foreach (var kvp in distribution.OrderBy(x => x.Key))
                {
                    writer.WriteLine($"{kvp.Key}\t{kvp.Value}");
                }
            }
            
            Console.WriteLine($"Results also saved as tab-delimited: {outputFileTab}");
        }
    }
}
