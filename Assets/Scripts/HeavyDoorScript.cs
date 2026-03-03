using UnityEngine;

public class HeavyDoorScript : MonoBehaviour, IInteractable 
{
    [SerializeField] Stat requiredStat;
    
    [SerializeField] string description;
    
    [SerializeField] Animator animator;

    
    public string getDescription()
    {
        return description + " Необходимо " + requiredStat.statValue + " " + requiredStat.statName + ".";
    }

    public void interact(PlayerScript player)
    {
        
        if (player.stats.checkStat(requiredStat))
            
            animator.SetBool("isOpen", true);
    }
}
