using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
     void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"HIT FROM BEHIND! ({collision.gameObject})");
    }

     void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
}

