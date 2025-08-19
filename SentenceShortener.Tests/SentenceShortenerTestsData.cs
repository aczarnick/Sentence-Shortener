namespace SentenceShortener.Tests;

public class SentenceShortenerTestsData
{
    public static IEnumerable<object[]> Data()
    {
        yield return
        [
            "Repeated letter",
            "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",
            "a1a"
        ];
        
        yield return
        [
            "Complex sentence",
            "Many words telling a story; that no-body will remember.",
            "M2y w3s t4g a s3y; t2t no-b2y w2l r3r."
        ];
        
        yield return
        [
            "Only non-alphanumeric characters",
            " -;:-='\"\\/`.~<>",
            " -;:-='\"\\/`.~<>"
        ];
        
        yield return
        [
            "Words separated by each non-alphanumeric characters",
            "word word-word;word:word-word=word'word\"word\\word/word`word~word.",
            "w2d w2d-w2d;w2d:w2d-w2d=w2d'w2d\"w2d\\w2d/w2d`w2d~w2d."
        ];
        
        yield return
        [
            "single letter",
            "i",
            "i"
        ];
        
        yield return
        [
            "double letter",
            "at",
            "at"
        ];
        
        yield return
        [
            "double repeated letter",
            "mm",
            "mm"
        ];
        
        yield return
        [
            "triple repeated letter",
            "mmm",
            "m1m"
        ];
        
        yield return
        [
            "Every distinct letter and alphanumeric character",
            "aabcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789a",
            "a62a"
        ];
        
        yield return
        [
            "Using something with Medial Capitals",
            "PowerPoint",
            "P7t"
        ];
    }
}