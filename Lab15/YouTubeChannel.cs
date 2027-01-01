public class YouTubeChannel
{
    private readonly List<IObserver> _subscribers = new();

    public void Subscribe(IObserver subscriber)
    {
        _subscribers.Add(subscriber);
    }

    public void Unsubscribe(IObserver subscriber)
    {
        _subscribers.Remove(subscriber);
    }

    public void UploadVideo(string title)
    {
        Console.WriteLine($"\nNew video uploaded: {title}");

        foreach (IObserver subscriber in _subscribers)
        {
            subscriber.Update($"A new video is available: {title}");
        }
    }
}
