using System;
using System.Collections.Generic;

namespace CloudFileManagerAPI.Models;

public partial class Filemaster
{
    public int FileId { get; set; }

    public string? FileName { get; set; }

    public int? UserId { get; set; }

    public int? FileType { get; set; }

    public int? IsActive { get; set; }

    public DateTime CreateDate { get; set; }

    public string? FileUrl { get; set; }
}
