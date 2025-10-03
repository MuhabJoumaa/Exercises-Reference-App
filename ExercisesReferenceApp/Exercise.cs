namespace ExercisesReferenceApp
{
    public class Exercise
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Technique { get; set; }
        public int Approaches { get; set; }

        public Exercise(string name, string description, string technique, int approaches)
        {
            this.Name = name;
            this.Description = description;
            this.Technique = technique;
            this.Approaches = approaches;
        }
    }
}
