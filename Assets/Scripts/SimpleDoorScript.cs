using UnityEngine;

public class SimpleDoorScript : MonoBehaviour, IInteractable
{
   
    [TextArea]
    [SerializeField] string description;
    
    [SerializeField] bool isOpen = false;
    
    [SerializeField] Animator animator;
    

    private void Start()
    {
        animator.SetBool("isOpen", isOpen);
    }

    public void interact(PlayerScript player) 
    {
        isOpen = !isOpen;
        animator.SetBool("isOpen", isOpen);
    }

    public string getDescription()
    {
        return description;
    }
}
