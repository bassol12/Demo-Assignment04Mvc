namespace Demo.PL.ViewModels.DepartmentViewModel
{
    public class DepartmentEditViewModel
    {

        public string name { get; set; }
        public string ?description { get; set; }

        public string? code { get; set; }
        public DateOnly DateOfCreation { get; set; }
    }
}
