using DotNetCore.CAP;

namespace ApiDemo.Api;

/// <summary>
/// CAP 演示消息
/// </summary>
public sealed record DemoCapMessage(Guid Id, string Text);

/// <summary>
/// CAP 演示订阅器
/// </summary>
public sealed class DemoCapSubscriber : ICapSubscribe
{
    /// <summary>
    /// 接收演示消息
    /// </summary>
    [CapSubscribe("demo.cap")]
    public Task HandleAsync(DemoCapMessage message)
    {
        Console.WriteLine($"收到 CAP 消息：{message.Id} - {message.Text}");
        return Task.CompletedTask;
    }
}
