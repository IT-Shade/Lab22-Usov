int CountFrequentWords(Dictionary<string, int> frequencies, int limit)
{
    int count = 0;

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        if (entry.Value >= limit)
        {
            count++;
        }
    }

    return count;
}