using UnityEngine;

public static class RandomUtils
{
    public static int RandomSign()
    {
        return Random.Range(0, 2) * 2 - 1;
    }
}
