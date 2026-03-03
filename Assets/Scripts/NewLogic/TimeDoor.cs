using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class TimeDoor : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float openDuration = 5f;
    public void OpenAndCloseDoorTemporarily()
    {
        if (animator != null && animator.GetBool("isOpen") == false)
        {
            StartCoroutine(OpenAndCloseRoutine());
        }
    }

    private IEnumerator OpenAndCloseRoutine()
    {
        animator.SetBool("isOpen", true);

        yield return new WaitForSeconds(openDuration);
        animator.SetBool("isOpen", false);
    }
}
