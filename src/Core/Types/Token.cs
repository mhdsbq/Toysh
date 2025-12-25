abstract record Token();

record WordToken(string Value) : Token;
record OperatorToken(OperatorType Type) : Token;
record RedirectToken(FileDescriptor Fd, bool Append) : Token;
record EofToken() : Token;