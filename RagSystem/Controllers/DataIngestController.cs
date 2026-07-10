using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RagSystem.Models;
using RagSystem.Services;

namespace RagSystem.Controllers;

public class DataIngestController : Controller
{
    private readonly IDatabaseMetadataService _metadataService;
    private readonly ISqlIngestionService _ingestionService;

    public DataIngestController(IDatabaseMetadataService metadataService, ISqlIngestionService ingestionService)
    {
        _metadataService = metadataService;
        _ingestionService = ingestionService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await BuildViewModelAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DataIngestVM model)
    {
        model.Tables = await GetTablesAsync();

        if (string.IsNullOrWhiteSpace(model.SelectedTable))
        {
            model.ErrorMessage = "Please select a table.";
            return View(model);
        }

        try
        {
            var (rows, chunks) = await _ingestionService.IngestTableAsync(model.SelectedTable, model.ChunkSize);
            model.RowsLoaded = rows;
            model.ChunksGenerated = chunks;
            model.EmbeddingsStored = chunks;
            model.SuccessMessage = "Ingestion completed successfully.";
            return View(model);
        }
        catch (Exception ex)
        {
            model.ErrorMessage = ex.Message;
            return View(model);
        }
    }

    private async Task<DataIngestVM> BuildViewModelAsync()
    {
        return new DataIngestVM
        {
            Tables = await GetTablesAsync()
        };
    }

    private async Task<List<SelectListItem>> GetTablesAsync()
    {
        var tables = await _metadataService.GetUserTablesAsync();
        return tables.Select(table => new SelectListItem
        {
            Value = table,
            Text = table
        }).ToList();
    }
}
