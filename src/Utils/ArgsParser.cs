record ParsedArgs(string[] Positional, HashSet<string> Flags, Dictionary<string, string> Options);

static class ArgsParser
{
    public static ParsedArgs Parse(string[] args)
    {
        var positional = new List<string>();
        var flags = new HashSet<string>();
        var options = new Dictionary<string, string>();

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (arg.StartsWith("--"))
            {
                options[arg[2..]] = args[++i];
                continue;
            }

            // starts with '-' => positional. eg: -r, -n
            if (arg.StartsWith('-'))
            {
                flags.Add(arg[1..]);
                continue;
            }

            positional.Add(arg);
        }

        return new ParsedArgs([.. positional], flags, options);
    }
}