namespace ContentNegotiationDemo.Models
{
    public class Vehicle
    {
        public Guid Id { get; set; }
        public string ModelName { get; set; }
        public string RegistrationNumber { get; set; }
        public int Milage { get; set; }
        public bool IsSUV { get; set; }
    }
}
