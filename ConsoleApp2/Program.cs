//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using ConsoleApp2;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
class Program
{
    static  void Main(string[] args)
    {
        string[] menuItems = { "Espresso", "Latte", "Cappuccino", "Croissant", "Cake" };
        int[] prices = { 2500, 3500, 4000, 3000, 4500 };

        for(int i = 0; i < menuItems.Length; i++)
        {
            Console.WriteLine($"{i+1}. {menuItems[i]}: {prices[i]}");
        }

        int[] carts = new int[5];
        int totalBill = 0;
        bool isOrder = true;


        do
        {
            Console.WriteLine("Choose The Menu Items (1-5):");
            int choice = Convert.ToInt32(Console.ReadLine()) - 1;
            Console.WriteLine("Choose The Quantity:");
            int quantity = Convert.ToInt32(Console.ReadLine());

            carts[choice] += quantity;
            totalBill += prices[choice] * quantity;

            Console.WriteLine("Do you want to order more? (y/n)");
            string orderMore = Console.ReadLine();
            isOrder = ("Y" == orderMore.ToUpper());

        } while (isOrder);

        Console.WriteLine("Your Order Summary:");
        for (int i = 0; i < carts.Length; i++)
        {
            if (carts[i] > 0)
            {
                Console.WriteLine($"{menuItems[i]} x {carts[i]} = {prices[i] * carts[i]}");
            }
        }
        Console.WriteLine($"Total Bill: {totalBill}");
        Console.WriteLine("Thank you for your order!");
    }
    
}
public interface IStudent
{
    void DisplayStudentCount();
}

public class Student : IStudent
{  
    public string Name { get; set; }
    public int Age { get; set; }
    public bool IsActive { get; set; }
    public int StudentCount { get; set; } = 0;
    public Student()
    {
        IsActive = true;
        StudentCount++;
        Console.WriteLine("Student Default constructor");
    }
    public Student(string name)
    {
        Name = name;
        IsActive = true;
        StudentCount++;
        Console.WriteLine("Student Parameterized constructor");
    }

    public Student(string name, int age)
    {
        Name = name;
        Age = age;
        IsActive = true;
        StudentCount++;
        Console.WriteLine("Student Parameterized constructor with 2 parameters");
    }

    public void DisplayStudentCount()
    {
        Console.WriteLine($"Student Count {StudentCount}");
    }

    public void study(string subject)
    {
        Console.WriteLine($"{Name} is studying {subject}");
    }

    public void study(string subject,int hours)
    {
        Console.WriteLine($"{Name} is studying {subject} for {hours} hours");
    }
}

public class OnlineStudent:Student
{
    public OnlineStudent(string name, int age) : base(name, age)
    {
        Console.WriteLine("OnlineStudent Parameterized constructor with 2 parameters");
    }
    public void ZoomClass()
    {
        Console.WriteLine($"{Name} is attending a Zoom class");
    }
}
public class Person
{
    private int _age;
    public int age
    {
        get { return _age; }
        set { 
            if(value < 0 || value > 200)
            {
                throw new ArgumentException("Age must be between 0 and 200");
            }
            _age = value;
        }
    }
    public string fristName { get; set; } 
    public string lastName { get; set; }

    public string fullName
    {
        get
        {
            return $"{fristName} {lastName}";
        }
    }
}
public static class SecurityUtility
{
    public static string HashPassword(string rawPassword)
    {
        byte[] pwd = Encoding.ASCII.GetBytes(rawPassword);
        return Convert.ToBase64String(pwd);
    }
}

public static class UserAuthHelper
{
    public static bool IsAdminUser(User user)
    {
        return user != null && user.Role == "Admin" && user.IsActive;
    }
}
public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public String Role { get; set; }
    public String Password { get; set; }
    public bool IsActive { get; set; }
    public void UserDetail()
    {
        Console.WriteLine("Name is {0}, Role is {1}",Name,Role);
    }
}

