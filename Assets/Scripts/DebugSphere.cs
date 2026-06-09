using UnityEngine;

public class DebugSphere : MonoBehaviour
{
    private void OnDrawGizmos() {

        Gizmos.color = new Color(1, 0, 0, 0.5f); 
        Gizmos.DrawSphere(transform.position, transform.localScale.x / 10f);
    }
}
