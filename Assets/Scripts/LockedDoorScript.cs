using UnityEngine;

public class LockedDoorScript : MonoBehaviour, IInteractable
{
    
    [SerializeField] Key requiredKey;
    
    [TextArea]
    [SerializeField] string description;
    
    [SerializeField] Animator animator;
    

    public string getDescription()
    {
        return description;
        
    }

    public void interact(PlayerScript player)
    {
        if (player.inventory.removeKey(requiredKey))
            animator.SetBool("isOpen", true);
        
    }
}
