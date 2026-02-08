using Core;
using Host.Http.Extensions;

var builder = WebApplication.CreateBuilder(args);


builder.Services.ConfigureServices();
builder.Services.AddControllers();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

var registry = app.Services.GetRequiredService<ToolRegistry>();

registry.Register(
    new ToolDefinition { Name = "loan.search_offers", Description = "Search loan offers" },
    new DummyLoanHandler()
);

app.Run();


sealed class DummyLoanHandler : IToolHandler
{
    public Task<object?> HandleAsync(object? arguments, CancellationToken cancellationToken)
    {
        return Task.FromResult<object?>(new
        {
            offers = new[]
            {
                new { bank = "BankA", rate = 3.19m, monthlyPayment = 2450 },
                new { bank = "BankB", rate = 3.45m, monthlyPayment = 2520 }
            }
        });
    }
}