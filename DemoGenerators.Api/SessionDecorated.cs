using DemoGenerators.Domain;
using DemoGenerators.Shared.Attributes;

namespace DemoGenerators.Api;

[GeneratedDecorator]
public abstract partial class SessionDecoratorBase: IDbSession
{
    private void IgnoredMethod()
    {
    }
}

[RegisterDecorator<IDbSession>]
public class SessionDecorated(IDbSession session) : SessionDecoratorBase(session)
{
    public override Todo? GetById(int id)
    {
        var task = base.GetById(id);
        return task is not null
            ? task with { Title = task?.Title + ", please" }
            : null;
    }
}