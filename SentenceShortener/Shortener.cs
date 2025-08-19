using System.Runtime.CompilerServices;

namespace SentenceShortener;

// In the programming language of your choice,
// write a program that parses a sentence and replaces each word with the following:
// first letter, number of distinct characters between first and last character, and last letter.
// For example, Smooth would become S3h. Words are separated by spaces or non-alphabetic characters
// and these separators should be maintained in their original form and location in the answer.
// A few of the things we will be looking at is accuracy,
// efficiency, solution completeness.
// Please include this problem description in the comment at the top of your solution.
public class Shortener
{
    public string Shorten(string sentence)
    {
        // Get a span for efficient operations
        ReadOnlySpan<char> span = sentence.AsSpan();
        // create new span that will hold new shortened words
        // span will not be larger than original span if shortening correctly.
        Span<char> shortened = stackalloc char[span.Length];
        int currentIndex = 0;

        // TODO: Clarification needed about whether a capitalization is
        // considered distinct or not eg: PowerPoint, FedEx,
        // This is currently case-sensitive,
        // to make case-insensitive change the comparer
        // would need a custom class that implements IEqualityComparer<char>
        // eg: new Hashset<char>(new MyCustomerCharIgnoreCaseComparer());
        // Could also bring this in through constructor, DI, etc.
        HashSet<char> seen = [];
        char? firstCharacterOfWord = null;
        char? lastCharacterOfWord = null;
        
        foreach (char c in span)
        {
            // if character is non-alphanumeric character, signal new word
            // eg: " ", ":", ".", etc.
            if (!IsAlphanumeric(c))
            {
                WriteWord(firstCharacterOfWord, lastCharacterOfWord, seen, shortened, ref currentIndex);
                shortened[currentIndex] = c;
                currentIndex++;

                // clear characters and seen words as we've hit a "new" word
                firstCharacterOfWord = null;
                lastCharacterOfWord = null;
                seen.Clear();
                
                continue;
            }

            if (firstCharacterOfWord is null)
            {
                firstCharacterOfWord = c;
                continue;
            }

            if (lastCharacterOfWord is null)
            {
                lastCharacterOfWord = c;
                continue;
            }
            
            // take the current last character and add it to the hashset
            // then set the last character to the value of the current character
            seen.Add(lastCharacterOfWord.Value);
            lastCharacterOfWord = c;
        }

        WriteWord(firstCharacterOfWord, lastCharacterOfWord, seen, shortened, ref currentIndex);
        
        // in cases where we shorten, the span will be bigger than what was written
        // so only ToString, to the current index.
        return shortened[..currentIndex].ToString();
    }

    public bool IsAlphanumeric(char c)
    {
        // moved to method in the case of replacement
        // could also use class/interface and Dependency Injection
        return char.IsLetterOrDigit(c);
    }

    /// <summary>
    /// Writes a word that was signaled as separated.
    /// </summary>
    /// <param name="firstCharOfWord">The first character of the word.
    /// 's' in "smooth"
    /// </param>
    /// <param name="lastCharOfWord">The last character of the word.
    /// 'h' in "smooth"
    /// </param>
    /// <param name="seenChars">A hashset of character seen in the word.
    /// ['m', 'o', 't' ] for "smooth"
    /// </param>
    /// <param name="shortenedSentence">The shortened sentence so far
    /// "T1e" in "The smooth water." given the current word is smooth.
    /// </param>
    /// <param name="currentIndex">
    /// Current index of the <paramref name="shortenedSentence"/>.
    /// <remarks>
    /// Ref int as integers are copy by value, so any changes to the index in this method
    /// would not be persisted outside of this method.
    /// </remarks>
    /// </param>
    private void WriteWord(
        char? firstCharOfWord, 
        char? lastCharOfWord, 
        HashSet<char> seenChars, 
        Span<char> shortenedSentence, 
        ref int currentIndex)
    {
        // nothing was written, repeated separators or ending.
        if (firstCharOfWord is null)
        {
            return;
        }

        shortenedSentence[currentIndex] = firstCharOfWord.Value;
        currentIndex++;

        // only one character was in the word, eg: a, I
        if (lastCharOfWord is null)
        {
            return;
        }
                
        // at least three character word, eg; bat, supercalifragilisticexpialidocious
        if (seenChars.Count > 0)
        {
            string seenCount = seenChars.Count.ToString();
            
            // loop through each character in the span, 10, would be '1', '0'.
            foreach (char seenChar in seenCount)
            {
                shortenedSentence[currentIndex] = seenChar;
                currentIndex++;
            }
        }
                
        // TODO: Clarification needed for final
        // Should "at" become "a0t" as it has 0 distinct characters between first and last character?
        // if so the above check for count should be removed.

        shortenedSentence[currentIndex] = lastCharOfWord.Value;
        currentIndex++;
    }
}