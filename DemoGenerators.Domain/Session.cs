namespace DemoGenerators.Domain;

public interface IDbSession
{
    Todo[] GetAll();
    Todo? GetById(int id);
}

public class DbSession : IDbSession
{
    private static Todo[] SampleTodos = new Todo[]
    {
        new(1, "Write unit tests"),
        new(2, "Create pull request", DateOnly.FromDateTime(DateTime.Now)),
        new(3, "Approve pull request", DateOnly.FromDateTime(DateTime.Now.AddDays(1))),
        new(4, "Cleanup stale branches"),
        new(5, "Clean the car", DateOnly.FromDateTime(DateTime.Now.AddDays(2)))
    };

    public Todo[] GetAll() => SampleTodos;
    public Todo? GetById(int id) => SampleTodos.FirstOrDefault(t => t.Id == id);
}

public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);