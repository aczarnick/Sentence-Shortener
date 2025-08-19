// See https://aka.ms/new-console-template for more information

Console.WriteLine("Welcome To String Shortener");

List<string> data =
[
    "HelloWorld",
    "Hi Mom",
    "Many words telling a story that no-body will remember.",
];

var shortener = new SentenceShortener.Shortener();

foreach (string sentence in data)
{
    Console.WriteLine($"Input: {sentence}");
    var shortened = shortener.Shorten(sentence);
    Console.WriteLine($"Output: {shortened}");
    Console.WriteLine();
}

