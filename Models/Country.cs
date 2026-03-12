using System.ComponentModel.DataAnnotations;

public class Country
{
    public int Id { get; set; }
    // set max length to 60
    [StringLength(60)]
    public required string Name { get; set; }
    // initializes ints as 0
    public int Gold { get; set; }
    public int Silver { get; set; }
    public int Bronze { get; set; }
}