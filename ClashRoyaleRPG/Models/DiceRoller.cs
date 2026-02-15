using System;


namespace ClashRoyaleRPG.Models;

public static class DiceRoller
{
    private static readonly Random Random = new Random();

    public static int Roll(int faces)
    {
        return Random.Next(1, faces + 1);
    }

    public static int RollMultiple(int nombreDes, int faces)
    {
        int total = 0;
        for (int i = 0; i < nombreDes; i++)
        {
            total += Roll(faces);
        }
        return total;
    }

    public static int RollAttributPoints()
    {
        return RollMultiple(4, 6);
    }
}