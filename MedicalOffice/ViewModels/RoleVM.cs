namespace MedicalOffice.ViewModels
{
    public class RoleVM
    {
        public string RoleId { get; set; } = ""; // ID of role

        public string RoleName { get; set; } = ""; // Name of role

        public bool Assigned { get; set; } = false; // Initialize defualts be defuakt
    }
}
