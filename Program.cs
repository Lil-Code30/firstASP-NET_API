
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Rewrite;

var builder = WebApplication.CreateBuilder(args);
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
app.MapGet("/api/todos", () => todos);

app.MapGet("/api/todos/{id}",Results<Ok<Todo>, NotFound> (int id) =>
{
    var todo = todos.SingleOrDefault(x => x.Id == id);
    return todo is null ? TypedResults.NotFound() : TypedResults.Ok(todo);
   
});

app.MapPost("/api/todos", (Todo task) =>
{
    todos.Add(task);
    return TypedResults.Created("/api/todos/{id}", task);
});

app.MapDelete("/api/todos/{id}", (int id) => {
    //var targetTodo = todos.Find(t => t.Id == id);
    //todos.Remove(targetTodo);
    todos.RemoveAll(t => t.Id == id);
    return TypedResults.NoContent();
});

app.Run();

public record Todo(int Id, string Name, DateTime DueDate, bool IsCompleted);
