// Given two strings ransomNote and magazine, return
// true if ransomNote can be constructed by using the
// letters from magazine and false otherwise.

string ransomNote = "a";
string magazine = "b";
string ransomNote1 = "aa";
string magazine1 = "ab";
string ransomNote2 = "aa";
string magazine2 = "aab";

Console.WriteLine(CanConstruct(ransomNote, magazine)); // Output: False
Console.WriteLine(CanConstruct(ransomNote1, magazine1)); // Output: False
Console.WriteLine(CanConstruct(ransomNote2, magazine2)); // Output: True

bool CanConstruct(string ransomNote, string magazine)
{
    var charCount = new Dictionary<char, int>();
    foreach (var c in magazine)
    {
        if (charCount.ContainsKey(c))
            charCount[c]++;
        else
            charCount[c] = 1;
    }
    foreach (var c in ransomNote)
    {
        if (!charCount.ContainsKey(c) || charCount[c] == 0)
            return false;
        charCount[c]--;
    }
    return true;
}

