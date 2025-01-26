using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace BuySaleStrap.Data;

public partial class Profile
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Address { get; set; }
    public string PostalCode { get; set; }
    public string AspNetUserId { get; set; }
    public virtual IdentityUser AspNetUser { get; set; }
}
