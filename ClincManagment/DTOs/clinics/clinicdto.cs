namespace ClincManagment.DTOs.clinics
{
    public class clinicdto
    {
        public int id { get; set; } = 0;
        public string name { get; set; } = null!;
        public string speciality { get; set; } = null!;
        public string phone { get; set; } = null!;
        public string location { get; set; } = null!;
        public bool isactive { get; set; } = true ;
    }
}
