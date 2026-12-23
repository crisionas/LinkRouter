using System.Text;

namespace LinkRouter.Launching;

static class CommandLine
{
    public static IReadOnlyList<string> Split(string? text)
    {
        var parts = new List<string>();
        var current = new StringBuilder();
        var quoted = false;
        foreach (var c in text ?? "")
        {
            if (c == '"')
            {
                quoted = !quoted;
            }
            else if (char.IsWhiteSpace(c) && !quoted)
            {
                Flush(parts, current);
            }
            else
            {
                current.Append(c);
            }
        }

        Flush(parts, current);
        return parts;
    }

    static void Flush(List<string> parts, StringBuilder current)
    {
        if (current.Length > 0)
        {
            parts.Add(current.ToString());
            current.Clear();
        }
    }
}
