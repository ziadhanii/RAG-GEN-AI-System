using Microsoft.AspNetCore.Mvc.Rendering;

namespace RagSystem.Models;

public class DataIngestVM
{
    public List<SelectListItem> Tables { get; set; } = [];
    public string? SelectedTable { get; set; }
    public int ChunkSize { get; set; } = 500;
    public int RowsLoaded { get; set; }
    public int ChunksGenerated { get; set; }
    public int EmbeddingsStored { get; set; }
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }
}
