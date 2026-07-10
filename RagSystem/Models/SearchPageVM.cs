namespace RagSystem.Models;

public class SearchPageVM
{
    public string Query { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public List<SearchResultVM> Results { get; set; } = [];
}
