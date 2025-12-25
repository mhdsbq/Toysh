abstract record AstNode();
abstract record BinaryNode(AstNode Left, AstNode Right) : AstNode;

record CommandNode(string Command, string[] Args) : AstNode;
record RedirectNode(AstNode Left, string Right, FileDescriptor Fd, bool Append) : AstNode;
