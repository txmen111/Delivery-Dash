using UnityEngine;

public class SpeedCollision : MonoBehaviour
{
    public void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            Debug.Log("Collided with Boost");
        }
    }
}
