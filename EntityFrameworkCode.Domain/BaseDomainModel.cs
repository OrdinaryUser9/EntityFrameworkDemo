namespace EntityFrameworkCode.Domain;

public abstract class BaseDomainModel
{
    public int Id { get; set; }
    public DateTime CreatedTime { get; set; }
    public DateTime ModifiedTime { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
}
