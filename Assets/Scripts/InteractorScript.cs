using UnityEngine;
using UnityEngine.AI;
using TMPro; 

public class InteractorScript : MonoBehaviour
{
   
    [SerializeField] PlayerScript player;
    
    [SerializeField] TMP_Text messageText;
   

    public IInteractable interactable = null;
   

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Interactable")) 
        {
            //Debug.Log("Yes");
            interactable = other.GetComponent<IInteractable>();
            if (interactable != null) messageText.text = interactable.getDescription();            
        }
    }

    private void OnTriggerExit(Collider other) 
    {
        if (other.CompareTag("Interactable"))
        {
            interactable = null;
            messageText.text = "";
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.E)) 
        {
            if (interactable != null) 
            {
                if ((interactable as UnityEngine.Object) == false) 
                    interactable = null;
                else
                    interactable.interact(player);
            }
        }
    }
}
