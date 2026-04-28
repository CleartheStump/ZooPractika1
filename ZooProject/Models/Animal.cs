namespace ZooProject.Models
{
    public class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LatinName { get; set; }
        public string Species { get; set; }
        public string Description { get; set; }
        public string Habitat { get; set; }
        public string Diet { get; set; }
        public int Lifespan { get; set; }
        public string ImageUrl { get; set; }
        public string FunFact { get; set; }
        public bool IsEndangered { get; set; }
    }
}