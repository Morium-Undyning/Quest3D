using UnityEngine;

public class KeyScript : MonoBehaviour, IInteractable 
{
    [SerializeField] Key key;
    

    
    public string getDescription()
    {
        return key.description;
    }

    
    public void interact(PlayerScript player)
    {
        player.inventory.addKey(key);
        Destroy(gameObject);
    }
}
