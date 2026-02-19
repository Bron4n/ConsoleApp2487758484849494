using System;

public interface INotifier
{
    void Send(string message);
}

public class EmailNotifier : INotifier
{
    public void Send(string message)
    {
        Console.WriteLine($"Email отправлен: {message}");
    }
}
public abstract class NotifierDecorator : INotifier
{
    protected INotifier _notifier;

    public NotifierDecorator(INotifier notifier)
    {
        _notifier = notifier;
    }

    public virtual void Send(string message)
    {
        _notifier.Send(message);
    }
}

public class LoggingDecorator : NotifierDecorator
{
    public LoggingDecorator(INotifier notifier) : base(notifier) { }

    public override void Send(string message)
    {
        Console.WriteLine("Лог: отправка сообщения");
        base.Send(message);
        Console.WriteLine("Лог: сообщение успешно отправлено.");
    }
}

public class SmsDecorator : NotifierDecorator
{
    public SmsDecorator(INotifier notifier) : base(notifier) { }

    public override void Send(string message)
    {
        base.Send(message);
        Console.WriteLine($"SMS отправлено: {message}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        INotifier notifier = new EmailNotifier();

        Console.WriteLine("Только Email");
        notifier.Send("Привет!");

        Console.WriteLine();

        notifier = new LoggingDecorator(notifier);

        Console.WriteLine("Email + Логирование");
        notifier.Send("Привет снова!");

        Console.WriteLine();

        notifier = new SmsDecorator(notifier);

        Console.WriteLine("Email + Логирование + SMS");
        notifier.Send("Третье сообщение!");

        Console.ReadLine();
    }
}
