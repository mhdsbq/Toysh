class AstLogger
{
    public static void Log(AstNode node)
    {
        Print(node, "", true);
        FileLogger.Log("---", showTime: false);
    }

    private static void Print(AstNode node, string indent, bool last)
    {
        var line = indent + (last ? "└─ " : "├─ ") + node.GetType().Name;

        if(node is CommandNode cn)
            line += $" (Name: {cn.Command})";

        FileLogger.Log(
            line,
            showTime: false
        );

        indent += last ? "   " : "│  ";

        switch (node)
        {
            case PipeNode p:
                Print(p.Left, indent, false);
                Print(p.Right, indent, true);
                break;
            case RedirectNode r:
                Print(r.Left, indent, true);
                break;

            case CommandNode:

                break;
        }
    }
}