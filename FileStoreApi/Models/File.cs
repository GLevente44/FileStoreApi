using System;
using System.Collections.Generic;
using System.Data;

namespace FileStoreApi.Models;

public partial class File
{
    public Guid Id { get; set; }

    public byte[] FileData { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public DateTime RegTime { get; set; }

    public virtual ICollection<File> Files { get; set; } = new List<File>();
}
