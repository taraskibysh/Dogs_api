using Dogs.DAL.Enums;

namespace Dogs.BLL.Dtos;

public class CreateDogDto
{
    public string Name { get; set; } = null!;

    public string? Colors { get; set; }
    
    public long? TailLenght { get; set; }
    
    public long? Weight { get; set; }
}