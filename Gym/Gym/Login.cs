using System;
namespace Gym
{
    public class Login
    {
        private readonly Dictionary<int, Member> members;


        public Login(Dictionary<int, Member> existingMembers)
        {
            members = existingMembers;
        }

        public Member LogIn()
        {
            Console.Clear();
            Console.WriteLine("=== Log In ===");
            Console.Write("Enter your Gym ID (6 digits): ");
            string input = Console.ReadLine();

            if (input.Length == 6 && int.TryParse(input, out int id) && members.ContainsKey(id))
            {
                var member = members[id];
                Console.Clear();
                Console.WriteLine($"Welcome back, {member.Name}!");
                Console.WriteLine("----------------------------");
                Console.WriteLine($"Email: {member.Email}");
                Console.WriteLine($"Height: {member.Height} m");
                Console.WriteLine($"Weight: {member.Weight} kg");
                Console.WriteLine($"BMI: {member.BMI:F2}");
                Console.WriteLine("----------------------------");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();

                return member;
            }
            else
            {
                Console.WriteLine("❌ Invalid Gym ID or member not found.");
                Console.WriteLine("Press Enter to return to menu...");
                Console.ReadLine();
                return null;
            }
        }

    }
}
