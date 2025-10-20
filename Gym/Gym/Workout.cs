using System;
namespace Gym
{
    public class Workout
    {
        public string Name { get; set; }
        public int Reps { get; set; }
        public DateTime Date { get; set; }


        public Workout(string name, int reps)
        {
            Name = name;
            Reps = reps;
            Date = DateTime.Now;
        }
        public override string ToString()
        {
            return $"{Date:yyyy-MM-dd}: {Name}- {Reps} reps";
        }
    }
}