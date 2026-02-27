using System;
namespace HW_16;
public abstract class Animal
{
 public string Name = " ";
    public void SetName(string name)
    {
        Name = name;
    }
    public string GetName()
    {
        return Name;
    }
    public abstract void Eat();
}
