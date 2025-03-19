using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StorageDisplay : MonoBehaviour
{
    // reference to store objects
    [SerializeField] private List<MeshRenderer> objects;
    [SerializeField] public ResourceType resoureType;

    public void Initialise()
    {
        objects = GetComponentsInChildren<MeshRenderer>().ToList();
        for (int i = 0; i < objects.Count; i++)
        {
            if (objects[i].transform.parent != this.transform) objects.Remove(objects[i]);
        }
    }

    // update objects to show number equal to stored food (up to 10)
    public void UpdateObjects(int num)
    {
        for (int i = 0; i < objects.Count; i++)
        {
            if (i < num)
            {
                objects[i].enabled = true;
            }
            else
            {
                objects[i].enabled = false;
            }
        }
    }
}
