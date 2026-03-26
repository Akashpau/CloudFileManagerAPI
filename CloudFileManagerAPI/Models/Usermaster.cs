using System;
using System.Collections.Generic;

namespace CloudFileManagerAPI.Models;

public partial class Usermaster
{
    public int UserId { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public int? IsActive { get; set; }
}
