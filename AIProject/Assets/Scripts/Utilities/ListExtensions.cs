using System;
using System.Collections;
using System.Collections.Generic;

// class for additional list handling functions

public static class ListExtensions
{
    static Random rnd;

    // function to shuffle list using modern fisher-yater algorithm
    public static IList<T> Shuffle<T>(this IList<T> list)
    {
        rnd ??= new Random();
        
        for (int index = list.Count - 1; index > 0; index--) 
        {
            int n = rnd.Next(index + 1);

            (list[index], list[n]) = (list[n], list[index]);
        }

        return list;
    }

    // function to remove invalid list items
    public static List<T> ValidateList<T>(List<T> list)
    {
        List<T> itemsToRemove = new List<T>();
        for (int i = 0; i < list.Count;  i++)
        {
            if (list[i] == null)
                itemsToRemove.Add(list[i]);
        }

        foreach (T item in itemsToRemove)
            list.Remove(item);

        return list;
    }
}
