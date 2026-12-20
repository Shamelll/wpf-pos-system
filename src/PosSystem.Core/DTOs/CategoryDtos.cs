namespace PosSystem.Core.DTOs
{
    // OUT: a category as the API returns it
    public record CategoryDto(int Id, string Name);

    // IN: POST /api/categories
    public record CreateCategoryRequest(string Name);
}
