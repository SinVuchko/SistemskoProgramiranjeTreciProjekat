using System;
using System.Collections.Generic;
using System.Linq;
using YoutubeNerServer.Models;

namespace YoutubeNerServer.Services;

public class NERService
{
    public List<string> ExtractEntities(IEnumerable<string> comments)
    {
        var entities = new List<string>();
        var fullText = string.Join(" ", comments);

        if (string.IsNullOrWhiteSpace(fullText))
            return entities;

        try
        {

            var tokens = fullText.Split(new[] { ' ', '.', ',', '!', '?', '"', '\'' }, StringSplitOptions.RemoveEmptyEntries);

            var cleanTokens = tokens.Where(t => t.Length > 3 && char.IsUpper(t[0])).Distinct();

            foreach (var token in cleanTokens)
            {
                var cleanWord = token.Trim();

                if (!entities.Contains(cleanWord))
                {
                    entities.Add(cleanWord);
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Log($"[NER GREŠKA] Došlo je do greške prilikom ekstrakcije entiteta: {ex.Message}");
        }

        return entities;
    }
}