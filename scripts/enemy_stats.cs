using System;
public class enemy
{
    private int health;
    public enemy(int health)
    {
        this.health = health;
    }
    public int Health
    {
        get {return health;}
        set {health = value;}
    }
    public void DisplayHealth()
    {
        Console.WriteLine($" Enemy Health: {health} ");
    }
}


