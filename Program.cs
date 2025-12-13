
using firstASP_API.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ITaskService>(new InMemoryTaskService());    
builder.Services.AddControllers();
builder.Services.AddDbContext<FirstAPIContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseRewriter(new RewriteOptions().AddRedirect("api/tasks/(.*)", "api/todos/$1"));

app.Use(async (context, next) =>
{
    Console.WriteLine($"[ {context.Request.Method} {context.Request.Path} - {DateTime.UtcNow}] Started");
    await next(context);
    Console.WriteLine($"[ {context.Request.Method} {context.Request.Path} - {DateTime.UtcNow}] Ended");

});

app.MapGet("/", () => "Hello World!");

var todos = new List<Todo>();
app.MapGet("/api/todos", (ITaskService service) => service.GetTodos()); 

app.MapGet("/api/todos/{id}",Results<Ok<Todo>, NotFound> (int id, ITaskService service) =>
{
    var todo = service.GetTodoById(id);
    return todo is null ? TypedResults.NotFound() : TypedResults.Ok(todo);
   
});

app.MapPost("/api/todos", (Todo task, ITaskService service) =>
{
    service.AddTodo(task);
    return TypedResults.Created("/api/todos/{id}", task);
}).AddEndpointFilter(async (context, next) =>
{
    var taskArgument = context.GetArgument<Todo>(0);
    var errors = new Dictionary<string, string[]>();

    if (taskArgument.DueDate < DateTime.UtcNow)
    {
        errors.Add(nameof(Todo.DueDate), ["Cannot have due date in the past "]);
    }

    if (taskArgument.IsCompleted)
    {
        errors.Add(nameof(Todo.IsCompleted), ["Cannot add completed todo."]);
    }

    if (errors.Count > 0) { 
        return Results.ValidationProblem(errors);
    }

   return await next(context);
});

app.MapDelete("/api/todos/{id}", (int id, ITaskService service) => {

    service.DeleteTodoById(id);
    return TypedResults.NoContent();
});

app.UseHttpsRedirection();
app.UseAuthentication();
app.MapControllers();
app.Run();

public record Todo(int Id, string Name, DateTime DueDate, bool IsCompleted);

interface ITaskService
{
    Todo? GetTodoById(int Id);
    List<Todo> GetTodos();
    void DeleteTodoById(int id);
    Todo AddTodo(Todo task);
}

public class InMemoryTaskService : ITaskService
{
    private readonly List<Todo> _tasks = new List<Todo>();

    public Todo? GetTodoById(int id)
    {
        return _tasks.SingleOrDefault(x => x.Id == id);
    }

    public List<Todo> GetTodos()
    {
        return _tasks;
    }

    public void DeleteTodoById(int id)
    {
        _tasks.RemoveAll(x => x.Id == id);
    }

    public Todo AddTodo(Todo task)
    {
        _tasks.Add(task);

        return task;
    }
}