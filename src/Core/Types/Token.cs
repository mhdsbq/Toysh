abstract record Token();

record WordToken(string Value) : Token;
record RedirectToken(FileDescriptor Fd, bool Append) : Token;
record PipeToken() : Token;
record EofToken() : Token;