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
        new(1, "Walk the dog"),
        new(2, "Do the dishes", DateOnly.FromDateTime(DateTime.Now)),
        new(3, "Do the laundry", DateOnly.FromDateTime(DateTime.Now.AddDays(1))),
        new(4, "Clean the bathroom"),
        new(5, "Clean the car", DateOnly.FromDateTime(DateTime.Now.AddDays(2)))
    };

    public Todo[] GetAll() => SampleTodos;
    public Todo? GetById(int id) => SampleTodos.FirstOrDefault(t => t.Id == id);
}

public record Todo(int Id, string? Title, DateOnly? DueBy = null, bool IsComplete = false);