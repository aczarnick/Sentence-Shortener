using BenchmarkDotNet.Attributes;

namespace SentenceShortener.Benchmarks;

[MemoryDiagnoser]
public class ShortenerBenchmark
{
    [Params(
        "smooth",
        "An actual sentence that has words with repeated letters like remember!",
        "AworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylongAworsecasewherethereisnotaseparatorandthestringisverylong")]
    public string Sentences { get; set; }
    
    private static readonly Shortener _shortener = new();
    
    [Benchmark]
    public string Shorten()
    {
        return _shortener.Shorten(Sentences);
    }
}