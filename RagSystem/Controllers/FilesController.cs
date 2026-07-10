using Microsoft.AspNetCore.Mvc;
using RagSystem.Models;
using RagSystem.Services;

namespace RagSystem.Controllers;

public class FilesController(IFileUploadService fileUploadService) : Controller
{
    private readonly IFileUploadService _fileUploadService = fileUploadService;

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(UploadFileVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _fileUploadService.UploadFileAsync(model);
            TempData["Message"] = "File uploaded and processed successfully.";
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Search()
    {
        return View(new SearchPageVM());
    }

    [HttpPost]
    public async Task<IActionResult> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            ModelState.AddModelError("Query", "Please enter a search query.");
            return View(new SearchPageVM { Query = query });
        }

        try
        {
            var results = await _fileUploadService.SearchInFileAsync(query);
            return View(new SearchPageVM
            {
                Query = query,
                Results = results
            });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("Query", ex.Message);
            return View(new SearchPageVM { Query = query });
        }
    }
}
