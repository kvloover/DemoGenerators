using DemoGenerators.Domain;
using DemoGenerators.Shared.Attributes;

namespace DemoGenerators.Api;

/* Manual */
// public class SessionDecorated(IDbSession session) : IDbSession
// {
//     public Todo[] GetAll() => session.GetAll();
//
//     public Todo? GetById(int id)
//     {
//         var task = session.GetById(id);
//         return task is not null
//             ? task with { Title = task?.Title + ", please" }
//             : null;
//     }
// }

/* Desired generation */
//
// public class SessionDecorated(IDbSession session) : SessionDecoratorBase(session)
// {
//     public override Todo? GetById(int id)
//     {
//         var task = base.GetById(id);
//         return task is not null
//             ? task with { Title = task?.Title + ", please" }
//             : null;
//     }
// }
//
// public abstract class SessionDecoratorBase(IDbSession session) : IDbSession
// {
//     public virtual Todo[] GetAll() => session.GetAll();
//
//     public virtual Todo? GetById(int id) => session.GetById(id);
// }

/* Generated */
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