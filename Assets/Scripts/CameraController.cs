using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform player;

    private void LateUpdate()
    {
        transform.position = new Vector3(player.position.x,transform.position.y,player.position.z);
    }
}
