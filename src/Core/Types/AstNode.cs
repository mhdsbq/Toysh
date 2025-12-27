abstract record AstNode();
abstract record BinaryNode(AstNode Left, AstNode Right) : AstNode;

record CommandNode(string Command, string[] Args) : AstNode;
record RedirectNode(AstNode Left, string File, FileDescriptor Fd, bool Append) : AstNode;
record PipeNode(AstNode Left, AstNode Right) : BinaryNode(Left, Right);
