using Aufgabe44;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IPolicyService, PolicyService>();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

string api1 = "https://restcountries.com/v3.1/name/deutschland";

app.MapGet(api1, () => Results.Ok());

string api2 = "https://jsonplaceholder.typicode.com/todos/1";

app.MapGet(api2, () => Results.Ok());

string api3 = "https://restcountries.com/v3.1/name/schweiz";

app.MapGet(api3, () => Results.Ok());

app.MapGet("/policies", async (IPolicyService svc) => Results.Ok(await svc.GetAllPoliciesAsync()));

app.MapGet("/policies/{id:int}", (int id, IPolicyService svc) =>
{
    var policy = svc.GetPolicyByIdAsync(id);
    return policy is not null ? Results.Ok(policy) : Results.NotFound();
});

app.MapPost("/policies", (Policy policy, IPolicyService svc) =>
{
    var createdPolicy = svc.AddNewPolicyAsync(policy);
    return Results.Created($"/policies/{createdPolicy.Id}", createdPolicy);
});

app.MapPut("/policies/{id:int}", async (Policy updatedPolicy, IPolicyService srv) => srv.UpdatePolicyAync(updatedPolicy)
);

app.MapDelete("/policies/{id:int}", (int id, IPolicyService svc) => svc.DeletePolicyAsync(id)
);

app.Run();

public class Policy
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Premium { get; set; }
}
