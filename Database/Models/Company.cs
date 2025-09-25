using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Database.Models;

namespace Database;

public partial class Company
{

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdCompany { get; set; }

    public string Name { get; set; } = null!;

    public int IdCountry { get; set; }

    //public List<User> Users { get; set; } = new();
}
