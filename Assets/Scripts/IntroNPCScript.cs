using UnityEngine;

public class IntroNPCScript : MonoBehaviour, IInteractable

{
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
        
        dialogue.getButton().onClick.AddListener(() => dialogue.gameObject.SetActive(false));
        
        dialogue.gameObject.SetActive(true);
        
    }

    private void OnTriggerExit(Collider other)
    {
        
        if (other.CompareTag("Player"))
            dialogue.gameObject.SetActive(false);
    }
}