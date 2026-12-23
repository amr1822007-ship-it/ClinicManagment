namespace ClincManagment.Entites
{
    public class clinic : BaseEntity
    {
        public string name { get; set; } = null;
        public string speciality { get; set;} = null;
        public string location { get; set; } = null;
        public string phone { get; set; } = null;
        public bool isActive { get; set; } = true;

    }
}
