namespace SnapFolioApp.Models;

public class Profile
{
    public int Id { get; set; }
    public string Name { get; set; }= null!;
    public string Title  { get; set; }= null!;
    public string ImageUrl { get; set; }= null!;
    public string Email { get; set; }= null!;
    public string PhoneNumber { get; set; }= null!;
    public string Location { get; set; }= null!;
    
}