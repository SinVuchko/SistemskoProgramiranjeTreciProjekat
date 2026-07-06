using System;
using System.Collections.Generic;
using System.Linq;

namespace YoutubeNerServer.Services;

public class NERService
{
    public List<string> ExtractEntities(List<string> comments)
    {
        var komentariSaEntitetima = new List<string>();

        foreach (var comment in comments)
        {
            if (string.IsNullOrWhiteSpace(comment)) continue;

            string[] words = comment.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            bool imaEntitet = false;
            foreach (string word in words)
            {
                if (word.Length > 1 && char.IsUpper(word[0]))
                {
                    imaEntitet = true;
                    break;
                }
            }

            if (imaEntitet)
            {
                komentariSaEntitetima.Add(comment);
            }
        }

        return komentariSaEntitetima;
    }
}