# Lab 15 – Observer Pattern

A C# console application demonstrating the Observer Design Pattern.

## Project files
- `IObserver.cs`: notification contract.
- `Subscriber.cs`: receives channel notifications.
- `YouTubeChannel.cs`: manages subscribers and notifies them when a video is uploaded.
- `Program.cs`: demonstrates subscribing, uploading, unsubscribing, and uploading again.

## Run
`dotnet run --project Lab15/ObserverPatternDemo.csproj`
