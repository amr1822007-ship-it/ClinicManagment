using ClinicManagment.Entites.Enums;
namespace ClinicManagment.DTOs.patients
{
    public class CreatePatientDto
    {
        public int id { get; set; }
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? email { get; set; } = null!;

        public DateOnly Dateofbirth { get; set; }
        public Gender gender { get; set; } 
    }
}
