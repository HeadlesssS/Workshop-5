public class Motorcycle : Vehicle
{
    public string HandleType { get; set; }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h, Handle Type: {HandleType}");
    }
}