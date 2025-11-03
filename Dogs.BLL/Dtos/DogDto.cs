using Dogs.DAL.Enums;

namespace Dogs.BLL.Dtos;

public class DogDto
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;

    public string Colors { get; set; }
    
    public long? TailLenght { get; set; }
    
    public long? Weight { get; set; }
}