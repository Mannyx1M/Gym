using System;
using System.Collections.Generic;

namespace Gym
{
    public class Signup
    {
        private Dictionary<int, Member> members;
        private Random rnd;


        public Signup(Dictionary<int, Member> existingMembers)
        {
            members = existingMembers;
            rnd = new Random();
        }

        public Member RegisterNewMember()
        {
            Console.Clear();
            Console.WriteLine("=== Sign Up ===");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Enter your email: ");
            string email = Console.ReadLine();

            Console.Write("Enter your weight in kg: ");
            float weight = float.Parse(Console.ReadLine());

            Console.Write("Enter your height in m: ");
            float height = float.Parse(Console.ReadLine());

            int gymId;
            do
            {
                gymId = rnd.Next(100000, 999999);
            }
            while (members.ContainsKey(gymId));

            float bmi = weight / (height * height);
            var member = new Member(gymId, name, email, height, weight, bmi);

            members[gymId] = member;

            Console.WriteLine($"\n✅ Thanks {name}, you are now registered!");
            Console.WriteLine($"Your Gym ID: {gymId}");
            Console.WriteLine($"Your BMI: {bmi:F2}");
            Console.WriteLine("\nPress Enter to return to the menu...");
            Console.ReadLine();

            return member;
        }
    }
}
