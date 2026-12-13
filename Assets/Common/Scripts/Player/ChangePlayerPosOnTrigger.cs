using UnityEngine;

public class ChangePlayerPosOnTrigger : MonoBehaviour
{
    [SerializeField] private GameObject targetPos;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
    
        // Reset speed
        var rb = other.gameObject.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.rotation = Quaternion.identity;
        rb.angularVelocity = Vector3.zero;
    
        other.gameObject.transform.position = targetPos.transform.position;
    }
}

