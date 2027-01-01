IMessageSender messageSender = new EmailSender();
MessageService messageService = new MessageService(messageSender);

messageService.Send("Hello from constructor dependency injection!");
