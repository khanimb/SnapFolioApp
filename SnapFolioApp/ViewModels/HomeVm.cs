using SnapFolioApp.Models;

namespace SnapFolioApp.ViewModels;

public class HomeVm
{
        public Slider Slider { get; set; }= null!;
        public Profile Profile { get; set; }= null!;
        public About About { get; set; }= null!;
}