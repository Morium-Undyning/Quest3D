using UnityEngine;
using UnityEngine.Events; 
using System; 

public class QuestLogScript : MonoBehaviour 
{
    [SerializeField] Quest activeQuest = null;
    [SerializeField] Quest LastQuests;
    public UnityEvent<string> onQuestChange; 

    private void Start()
    {
        if (activeQuest == null)
        {
            onQuestChange?.Invoke("");
        }
        else
        {
            onQuestChange?.Invoke(activeQuest.questDescription);
        }
    }

    public bool setActiveQuest(Quest quest) 
    {
        
        if (activeQuest == null)
        {
            activeQuest = quest;
            onQuestChange?.Invoke(activeQuest.questDescription);
            return true;
        }
        return false;
    }
    public void LastQuest() 
    {
        //Debug.Log("yy");
        activeQuest = LastQuests;
    }

    public bool completeQuest(int questID) 
    {
        if (activeQuest != null)
        {
            if (activeQuest.questID == questID)
            {
                activeQuest = null;
                onQuestChange?.Invoke("");
                return true;
            }
        }
        return false;
    }

    public int getQuestID() 
    {
        if (activeQuest == null) return -1;
        return activeQuest.questID;
    }
}