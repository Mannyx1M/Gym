using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Gym
{
    public class Menu
    {
        private readonly Login loginSystem;
        private readonly Signup signupSystem;
        private readonly Dictionary<int, Member> members;
        private const string FilePath = "members.json";


        public Menu()
        {
            // loading members of JSON file
            members = new Dictionary<int, Member>();
            loginSystem = new Login(members);
            signupSystem = new Signup(members);
        }

        public void Show()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("🏋️  Welcome to Manny Gym System 🏋️");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Log In");
                Console.WriteLine("2. Sign Up");
                Console.WriteLine("3. About Manny Gym");
                Console.WriteLine("4. Exit");
                Console.WriteLine("====================================");
                Console.Write("Select an option (1-4): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var member = loginSystem.LogIn(); // get logged-in member
                        if (member != null)
                        {
                            ShowWorkoutMenu(member); // show workout tracker
                        }
                        break;
                    case "2":
                        signupSystem.RegisterNewMember();
                        break;
                    case "3":
                        ShowAbout();
                        break;
                    case "4":
                        Console.WriteLine("Thank you for visiting The Gym see you soon ");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option . Enter to try again.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void ShowAbout()
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("🏋️  About Manny Gym");
            Console.WriteLine("====================================");
            Console.WriteLine("Manny Gym helps you track your BMI and fitness progress.");
            Console.WriteLine("Developed by Manny 💪");
            Console.WriteLine("====================================");
            Console.WriteLine("Press Enter to return to the main menu...");
            Console.ReadLine();
        }

        private void ShowWorkoutMenu(Member member)
        {
            bool tracking = true;

            while (tracking)
            {
                Console.Clear();
                Console.WriteLine($"=== Workout Tracker for {member.Name} ===");
                Console.WriteLine("1. Add Workout");
                Console.WriteLine("2. View Workout History");
                Console.WriteLine("3. Back to Main Menu");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    //// this is the workouts happen.
                    case "1":
                        Console.Write("Workoutname : ");
                        string name = Console.ReadLine();
                        Console.Write("Number of reps: ");
                        if (int.TryParse(Console.ReadLine(), out int reps))
                        {
                            member.Workouts.Add(new Workout(name, reps));
                            SaveMembers(); // save workouts
                            Console.WriteLine("✅ Workout added!");
                        }
                        else
                        {
                            Console.WriteLine("❌ Invalid number of reps.");
                        }
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("=== Workout History ===");
                        if (member.Workouts.Count == 0)
                        {
                            Console.WriteLine("No workouts logged yet.");
                        }
                        else
                        {
                            foreach (var w in member.Workouts)
                                Console.WriteLine(w);
                        }
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
                        break;

                    case "3":
                        tracking = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Press Enter to try again.");
                        Console.ReadLine();
                        break;

                }
            }
        }

        //Json file
        private void SaveMembers()
        {
            var json = JsonSerializer.Serialize(members, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        //Loading from JSON file
        private Dictionary<int, Member> LoadMembers()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<Dictionary<int, Member>>(json) ?? new Dictionary<int, Member>();
            }
            else
            {
                return new Dictionary<int, Member>();
            }
        }
    }
}
