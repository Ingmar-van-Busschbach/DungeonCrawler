using UnityEngine;
using System.Collections.Generic;

public class NavMeshLocationService : MonoBehaviour
{
    [SerializeField] private Dictionary<GameObject, Vector2> locations = new Dictionary<GameObject, Vector2>();

    public void UpdateLocation(GameObject Object, Vector2 location)
    {
        locations[Object] = location;
    }

    public bool GetLocationValid(Vector2 location)
    {
         return !locations.ContainsValue(location);
    }
}
