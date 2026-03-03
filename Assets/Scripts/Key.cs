using UnityEngine;

[CreateAssetMenu(menuName = "SObjects/Key")]
public class Key : ScriptableObject

{
    public KeyType keyType;
    
    [TextArea]
    public string description;
   
}
