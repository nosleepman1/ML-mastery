using System;

namespace App;

class StatsEtudiant
{

    public static double calculerMoyenne(double[] moy)
    {
        return moy.Sum / moy.Length;
    }

    public static double trouverMax(double[] notes)
    {
        return Math.Max(notes);
    }

    public static double trouverMin(double[] notes)
    {
        return Math.Min(notes);
    }

    public static double compterAdmins(double[] notes)
    {
        int count = 0;
        for (int i = 0; i < notes.Length; i++)
        {
            if (notes[i] >= 10) count++;
        }
        return count;
    }

    public static void displayNotes(double[] notes)
    {
        foreach (double n in notes) Console.WriteLine($"Note{i}:  {n}");
    }
}