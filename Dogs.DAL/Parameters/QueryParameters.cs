using Dogs.DAL.Enums;

namespace Dogs.DAL.Parameters;

public class QueryParameters
{
    public string? Attribute { get; set; }

    public Order? Order { get; set; }
    
    public int? PageNumber { get; set; }
    
    public int? PageSize { get; set; }
}