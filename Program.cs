using Microsoft.EntityFrameworkCore;
using ErrorDetectorAI.Data;
using ErrorDetectorAI.Models;
using ErrorDetectorAI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options=>
options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddHttpClient<ReviewService>();
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.+
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapPost("/api/reviews/analyze", async (
    ReviewRequest request,
    ReviewService reviewService,
    AppDbContext db) =>
{
    var result = await reviewService.AnalyzeAsync(
        request.Language,
        request.Code,
        request.ErrorText);

    var review = new Review
    {
        Language = request.Language,
        Code = request.Code,
        ErrorText = request.ErrorText,
        Cause = result.Cause,
        FixedCode = result.FixedCode,
        Severity = result.Severity,
        Status = ReviewStatus.Open
    };

    db.Reviews.Add(review);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        review.Id,
        result.Cause,
        result.FixedCode,
        result.Severity,
        review.CreatedAt
    });
});

app.MapPost("/api/reviews", async (ReviewRequest request, AppDbContext db) =>
{
    var review = new Review
    {
        Language = request.Language,
        Code = request.Code,
        ErrorText = request.ErrorText,
        Status = ReviewStatus.Open
    };

    db.Reviews.Add(review);
    await db.SaveChangesAsync();

    return Results.Created($"/api/reviews/{review.Id}", review);
});

app.MapGet("/api/reviews", async (AppDbContext db) =>
    await db.Reviews
        .OrderByDescending(review => review.CreatedAt)
        .ToListAsync());


app.MapDelete("/api/reviews/{id}" , async (int id, AppDbContext db) =>
{
    var review = await db.Reviews.FindAsync(id);

    if(review is null)
        return Results.NotFound();

    db.Reviews.Remove(review);
    await db.SaveChangesAsync();

    return Results.NoContent();
});
app.Run();

public record ReviewRequest(
    string Language,
    string Code,
    string ErrorText
);
