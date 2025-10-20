using System;
namespace Gym
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public float Height { get; set; }
        public float Weight { get; set; }
        public float BMI { get; set; }

        public List<Workout> Workouts { get; set; } = new List<Workout>();


        public Member(int id, string name, string email, float height, float weight, float bmi)
        {
            Id = id;
            Name = name;
            Email = email;
            Height = height;
            Weight = weight;
            BMI = bmi;
        }
    }
}
