namespace lab_3.Models;

public class DriversDetails
{
    //Konstruktorn
    public DriversDetails (){}
    public int DriversID { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BirthDateYear { get; set; }
    public int TeamID { get; set; }
    public string TeamName { get; set; } = string.Empty;

}
