using UnityEngine;
using UnityEngine.Events; 

public class QuestNPCScript : MonoBehaviour, IInteractable
{
    [SerializeField] int questID;
    [TextArea]
    [SerializeField] string description;
    [TextArea]
    [SerializeField] string messageIfQuestNotTaken;
    [TextArea]
    [SerializeField] string messageIfQuestTaken;
    [SerializeField] DialoguePanelScript dialogue;
    public UnityEvent onQuestComplete;

    public string getDescription()
    {
        return description;
    }

    public void interact(PlayerScript player)
    {
        if (player.questLog.getQuestID() == questID)
        {
            dialogue.setText(messageIfQuestTaken);
            dialogue.getButton().onClick.RemoveAllListeners();
            dialogue.getButton().onClick.AddListener(() => onDialogueEnd(player));
        }
        else
        {
            dialogue.setText(messageIfQuestNotTaken);
            dialogue.getButton().onClick.RemoveAllListeners();
            dialogue.getButton().onClick.AddListener(() => questComplete(player));
        }
        dialogue.gameObject.SetActive(true);
    }

    public void onDialogueEnd(PlayerScript player)
    {
        player.questLog.completeQuest(questID);
        onQuestComplete?.Invoke();
        dialogue.gameObject.SetActive(false);
    }

    public void questComplete(PlayerScript player)
    {
        dialogue.gameObject.SetActive(false);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            dialogue.gameObject.SetActive(false);
    }
}
