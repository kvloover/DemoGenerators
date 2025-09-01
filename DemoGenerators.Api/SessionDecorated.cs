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
//     
//     public Todo SaveOrUpdate(Todo task) => session.SaveOrUpdate(task);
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
// public abstract partial class SessionDecoratorBase: IDbSession
// {
//     public virtual Todo[] GetAll() => session.GetAll();
//
//     public virtual Todo? GetById(int id) => session.GetById(id);
//
//     public virtual Todo SaveOrUpdate(Todo task) => session.SaveOrUpdate(task);
// }

/* Generated */
[GeneratedDecorator]
public abstract partial class SessionDecoratorBase: IDbSession
{
    // private void IgnoredMethod()
    // {
    // }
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