namespace LinkRouter.Routing;

static class LinkCleaner
{
    static readonly string[] TrackingKeys =
    [
        "fbclid", "gclid", "dclid", "gbraid", "wbraid", "msclkid", "yclid",
        "mc_cid", "mc_eid", "igshid", "_hsenc", "_hsmi", "mkt_tok",
    ];

    public static string Clean(string url)
    {
        for (var depth = 0; depth < 3 && Unwrap(url) is { } inner; depth++)
        {
            url = inner;
        }

        return StripTracking(url);
    }

    // Outlook, Teams and Google wrap links in a redirect that carries the real link in the query.
    static string? Unwrap(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return null;
        }

        var key = uri.Host switch
        {
            var host when host.EndsWith(".safelinks.protection.outlook.com", StringComparison.OrdinalIgnoreCase) => "url",
            "statics.teams.cdn.office.net" => "url",
            "www.google.com" or "google.com" when string.Equals(uri.AbsolutePath, "/url", StringComparison.Ordinal) => "q",
            _ => null,
        };
        var inner = key is null ? null : QueryValue(uri.Query, key);
        return Uri.TryCreate(inner, UriKind.Absolute, out var target) && IsWeb(target) ? inner : null;
    }

    static string? QueryValue(string query, string key) =>
        query
            .TrimStart('?')
            .Split('&')
            .Select(part => part.Split('=', 2))
            .Where(pair => pair.Length == 2 && pair[0].Equals(key, StringComparison.OrdinalIgnoreCase))
            .Select(pair => Uri.UnescapeDataString(pair[1]))
            .FirstOrDefault();

    static string StripTracking(string url)
    {
        var hash = url.IndexOf('#', StringComparison.Ordinal);
        var beforeHash = hash < 0 ? url : url[..hash];
        var question = beforeHash.IndexOf('?', StringComparison.Ordinal);
        if (question < 0)
        {
            return url;
        }

        var parts = beforeHash[(question + 1)..].Split('&');
        var kept = parts
            .Where(part => !IsTracking(part.Split('=', 2)[0]))
            .ToList();
        if (kept.Count == parts.Length)
        {
            return url;
        }

        var query = kept.Count == 0 ? "" : "?" + string.Join('&', kept);
        return beforeHash[..question] + query + (hash < 0 ? "" : url[hash..]);
    }

    static bool IsTracking(string key) =>
        key.StartsWith("utm_", StringComparison.OrdinalIgnoreCase)
            || TrackingKeys.Contains(key, StringComparer.OrdinalIgnoreCase);

    static bool IsWeb(Uri uri) =>
        string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal)
            || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal);
}
