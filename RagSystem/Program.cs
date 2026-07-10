using RagSystem.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddHttpClient<IEmbeddingService, OpenAiEmbeddingService>();
builder.Services.AddHttpClient<IAnswerGenerationService, GeminiAnswerGenerationService>();
builder.Services.AddScoped<IPineconeService, PineconeService>();
builder.Services.AddScoped<ISqlIngestionService, SqlIngestionService>();
builder.Services.AddScoped<IDatabaseMetadataService, DatabaseMetadataService>();
builder.Services.AddScoped<IRagSearchService, RagSearchService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
