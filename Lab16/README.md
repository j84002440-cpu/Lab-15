# Lab 16 – Constructor Dependency Injection

A C# console application demonstrating Constructor Dependency Injection.

## Project files
- `IMessageSender.cs`: common message-sender interface.
- `EmailSender.cs`: email implementation.
- `SmsSender.cs`: alternate SMS implementation.
- `MessageService.cs`: receives `IMessageSender` through its constructor.
- `Program.cs`: creates `EmailSender` and injects it into `MessageService`.

## Run
`dotnet run --project Lab16/ConstructorDI.csproj`

To use SMS instead, replace `new EmailSender()` with `new SmsSender()` in `Program.cs`.
