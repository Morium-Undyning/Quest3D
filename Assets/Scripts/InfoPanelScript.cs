using UnityEngine;
using TMPro; 

public class InfoPanelScript : MonoBehaviour
{
    
    [SerializeField] TMP_Text keys;
    

    
    public void updateKeys(int keys)
    {
        this.keys.text = keys.ToString();
    }
}
