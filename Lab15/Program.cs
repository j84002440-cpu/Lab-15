YouTubeChannel channel = new();

Subscriber alice = new("Alice");
Subscriber bob = new("Bob");
Subscriber charlie = new("Charlie");

channel.Subscribe(alice);
channel.Subscribe(bob);
channel.Subscribe(charlie);

channel.UploadVideo("Observer Pattern in C#");

channel.Unsubscribe(bob);

channel.UploadVideo("More Design Patterns");
