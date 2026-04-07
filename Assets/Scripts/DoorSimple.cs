using UnityEngine;
using UnityEngine.InputSystem;

public class DoorSimple : MonoBehaviour
{
    public float openAngle = 90f;
    public float speed = 2f;
    public float interactDistance = 3f;

    public Transform player;

    private bool isOpen = false;
    private Quaternion closedRot;
    private Quaternion openRot;

    void Start()
    {
        closedRot = transform.rotation;
        openRot = Quaternion.Euler(0, transform.eulerAngles.y + openAngle, 0);
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(player.position, transform.position);

        if (dist < interactDistance)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                isOpen = !isOpen;
            }
        }

        // Rotação suave
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            isOpen ? openRot : closedRot,
            Time.deltaTime * speed
        );
    }
}