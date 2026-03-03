using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour 
{
    [SerializeField] List<Key> keys = new List<Key>();
    
    public UnityEvent<int> onInventoryChange;
    

    private void Start()
    {
        onInventoryChange?.Invoke(keys.Count);
    }

    public void addKey(Key key)
    
    {
        keys.Add(key);
        onInventoryChange?.Invoke(keys.Count);
    }

    public bool removeKey(Key key)
    
    {
        if (keys.Count <= 0) return false;
        for (int i = 0; i < keys.Count; i++)
        {
            if (keys[i].keyType == key.keyType)
            
            {
                keys.RemoveAt(i);
                onInventoryChange?.Invoke(keys.Count);
                return true;
            }
        }
        return false;
    }
}
