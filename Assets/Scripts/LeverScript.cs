using UnityEngine;
using UnityEngine.Events; 

public class LeverScript : MonoBehaviour, IInteractable

{
    [TextArea]
    [SerializeField] string description;
    
    public UnityEvent onPool;
   
    bool used = false;
   
    Animator animator;

    private void Start() => animator = GetComponent<Animator>();

    public string getDescription()
    {
        return description;
    }

    public void interact(PlayerScript player)
    
    {
        if (!used)
        {
            used = true;
            //Debug.Log("Рычаг нажат!");
            if (animator != null)
                animator.SetBool("pulled", true);

            
            onPool?.Invoke();
        }
    }

    public void onAnimationEnd() 
    {
        onPool?.Invoke();
    }
}
