using UnityEngine;
using UnityEngine.AI; 

public class TrainerNPCScript : MonoBehaviour, IInteractable
{
    
    [SerializeField] Stat statAdded;
    
    [TextArea]
    [SerializeField] string description;
    
    [TextArea]
    [SerializeField] string message;
    
    [SerializeField] DialoguePanelScript dialogue;
    

    
    public string getDescription()
    {
        return description;
    }

    
    public void interact(PlayerScript player)
    
    {
        dialogue.setText(message);
        dialogue.getButton().onClick.RemoveAllListeners();
        dialogue.getButton().onClick.AddListener(() => onDialogueEnd(player));
        dialogue.gameObject.SetActive(true);
    }

    
    public void onDialogueEnd(PlayerScript player)
    
    {
        player.stats.addStat(statAdded);
        
        dialogue.gameObject.SetActive(false);
        
    }

    
    private void OnTriggerExit(Collider other)
    
    {
        if (other.CompareTag("Player"))
            dialogue.gameObject.SetActive(false);
    }
}
