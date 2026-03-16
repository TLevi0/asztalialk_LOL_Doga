using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Hos
{
    public string Name { get; }
    public string Title { get; }
    public string Category { get; }
    public double Hp { get; }
    public double MoveSpeed { get; }
    public double Armor { get; }

    public Hos(string sor)
    {
        string[] d = sor.Split(';');

        Name = d[0];
        Title = d[1];
        Category = d[2];
        Hp = Convert.ToDouble(d[3]);
        MoveSpeed = Convert.ToDouble(d[4]);
        Armor = Convert.ToDouble(d[5]);
    }

    public double ArmorLevel(int szint)
    {
        if (szint < 1 || szint > 18) return -1;

        double nov = 20;

        return Armor + nov * szint;
    }
}