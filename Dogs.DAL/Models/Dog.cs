using System.Drawing;

namespace Dogs.DAL.Models;

public class Dog
{
    public string Name { get; set; } = null!;

    public string Colors { get; set; } = null!;
    
    public long? TailLenght { get; set; }
    
    public long? Weight { get; set; }


}