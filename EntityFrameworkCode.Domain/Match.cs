using EntityFrameworkCode.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntityFrameworkCore.Domain;

public class Match : BaseDomainModel
{
    public int HomeTeamId { get; set; }
    public int AwayTeamId { get; set; }
    public decimal TicketPrice { get; set; }
    public DateTime Date { get; set; }
}
