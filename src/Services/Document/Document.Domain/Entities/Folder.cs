namespace Document.Domain.Entities;

/// <summary>
/// Represents a folder for organizing documents
/// </summary>
public class Folder : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Path { get; set; } = string.Empty; // e.g., "/Equipment/Manuals"
    
    // Hierarchy
    public Guid? ParentFolderId { get; set; }
    public Folder? ParentFolder { get; set; }
    
    // Permissions
    public bool IsPublic { get; set; }
    
    // Navigation
    public ICollection<Folder> SubFolders { get; set; } = new List<Folder>();
}
