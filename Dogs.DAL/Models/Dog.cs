using System.Drawing;
using Dogs.DAL.Enums;

namespace Dogs.DAL.Models;

public class Dog
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;

    public List<DogColors> Colors { get; set; } = new();
    
    public long? TailLenght { get; set; }
    
    public long? Weight { get; set; }


}