using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EntityFrameworkCode.Domain;

public class Coach : BaseDomainModel
{
    public string Name { get; set; }
    public int TeamId { get; set; }
}
