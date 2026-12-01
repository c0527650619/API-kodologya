namespace API_project_in_kodologya.models
{
    public enum Status { 
    פעיל,
    הוסר
    }

    public class Contact
    {
        public int Id { get; set; }
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

    }
}
