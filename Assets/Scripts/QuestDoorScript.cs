using UnityEngine;
using UnityEngine.AI; 

public class QuestDoorScript : MonoBehaviour, IInteractable 
{
    [SerializeField] Quest quest;
    [TextArea]
    [SerializeField] string description;
    [SerializeField] Animator animator;
    bool questGiven = false;

    public string getDescription()
    {
        return description;
    }

    public void interact(PlayerScript player)
    {
        if (questGiven == false)
            if (player.questLog.setActiveQuest(quest))
                questGiven = true;
    }

    public void doorOpen()
    {
        animator.SetBool("isOpen", true);
    }
}