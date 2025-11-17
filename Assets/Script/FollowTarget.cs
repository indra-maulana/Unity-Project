using UnityEngine;

public class FollowTarget : MonoBehaviour
{
    // Seret objek Physics_Boat Anda ke slot ini di Inspector
    public Transform target; 

    void FixedUpdate()
    {
        // Salin posisi dan rotasi dari target
        transform.position = target.position;
        transform.rotation = target.rotation;
    }
}