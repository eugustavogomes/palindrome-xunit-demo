namespace PalindromeFunction
{
    public class PalindromeService
    {
        public bool IsPalindrome(string word)
        {
            if (string.IsNullOrEmpty(word) || word.Length < 3)
            {
                return false;
            }
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] != word[word.Length - 1 - i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}