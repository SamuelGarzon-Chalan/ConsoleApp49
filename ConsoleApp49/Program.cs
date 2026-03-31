using System;

public class Player
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int ExperiencePoints { get; set; }

    public void TakeDamage(int amount)
    {
        Health = Health - amount;
        Console.WriteLine("player took damage");
    }

    public void AddExperience(int amount)
    {
        ExperiencePoints = ExperiencePoints + amount;
    }

    public void Show()
    {
        Console.WriteLine(Name + " hp:" + Health + " xp:" + ExperiencePoints);
    }
}
