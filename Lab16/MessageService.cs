public class MessageService
{
    private readonly IMessageSender _messageSender;

    public MessageService(IMessageSender messageSender)
    {
        _messageSender = messageSender;
    }

    public void Send(string message)
    {
        _messageSender.SendMessage(message);
    }
}
