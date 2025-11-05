using System;
using System.Collections.Generic;

namespace FMS_SERVER.Models;

public partial class EmployeeMaster
{
    public int EmployeeId { get; set; }

    public string? EmployeeCode { get; set; }

    public string? EmployeeName { get; set; }

    public string? Address { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public bool? Active { get; set; }

    public string? UserId { get; set; }

    public string? IpAddress { get; set; }

    public string? BaseCurrency { get; set; }

    public string? Country { get; set; }
}
