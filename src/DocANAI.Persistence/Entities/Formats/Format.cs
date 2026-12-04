using CSharpFunctionalExtensions;
using JetBrains.Annotations;

namespace DocANAI.Persistence.Entities.Formats;

public sealed class Format : Entity<string>
{
    public string Extension => Id;
    public int MaxSize { get; private set; }
    public string MimeType { get; private set; }
    public FileRoles Roles { get; private set; }
    
    private Format(string extension, int maxSize, string mimeType, FileRoles roles)
    {
        Id = extension;
        MaxSize = maxSize;
        MimeType = mimeType;
        Roles = roles;
    }

    public static Format Create(string extension, int maxSize, string mimeType, FileRoles roles)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(extension);
        ArgumentException.ThrowIfNullOrWhiteSpace(mimeType);
        if ((roles & ~(FileRoles.Input | FileRoles.Output)) != 0)
            throw new ArgumentOutOfRangeException(nameof(roles), roles, "Invalid file role");
        
        return new Format(extension, maxSize, mimeType, roles);
    }
    
    /// <summary>
    /// Для EF Core
    /// </summary>
    [UsedImplicitly]
    #pragma warning disable CS8618
    private Format() {}
    #pragma warning restore CS8618
}