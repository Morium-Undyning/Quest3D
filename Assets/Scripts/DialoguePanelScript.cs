using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class DialoguePanelScript : MonoBehaviour
{
   
    [SerializeField] TMP_Text text;
    
    [SerializeField] Button button;
    

    public void setText(string message) 
    {
        text.text = message;
    }

    public Button getButton() 
    {
        return button;
    }
}