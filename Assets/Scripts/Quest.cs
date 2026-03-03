using UnityEngine;

[CreateAssetMenu(menuName = "SObjects/Quest")]
public class Quest : ScriptableObject
{
    public int questID;
    [TextArea]
    public string questDescription;
}
