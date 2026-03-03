using UnityEngine;
using TMPro; 

public class QuestUIScript : MonoBehaviour
{
    
    [SerializeField] TMP_Text questDescription;
    

    
    public void updateQuestDescription(string description)
    
    {
        questDescription.text = description;
    }
}
