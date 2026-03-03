using UnityEngine;

public class DoorWithoutHandleScript : MonoBehaviour

{
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }


    public void doorOpen()
    {
        animator.SetBool("isOpen", true);
    }

    public void doorClose()
    {
        animator.SetBool("isOpen", false);
    }
}
