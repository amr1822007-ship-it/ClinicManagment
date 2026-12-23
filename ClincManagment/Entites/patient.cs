using ClincManagment.Entites;
using ClinicManagment.Entites.Enums;
namespace ClinicManagment.Entites
{
    public class patient : BaseEntity
    {
        public string Name { get; set; } = null;
        public string Phone { get; set; } = null;
        public string email { get; set; } = null;
        public DateOnly dateofbirth { get; set;}
        public Gender gender { get; set; }

    }
}
