// See https://aka.ms/new-console-template for more information

using BenchmarkDotNet.Running;
using SentenceShortener.Benchmarks;

Console.WriteLine("Hello, Benchmarks!");

BenchmarkRunner.Run<ShortenerBenchmark>();