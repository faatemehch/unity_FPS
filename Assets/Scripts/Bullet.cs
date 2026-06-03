using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            print("Hit " + collision.gameObject.name + "!");
            Destroy(gameObject);
            // Destroy(collision.gameObject, .5f);
        }
        else if(collision.gameObject.CompareTag("Wall"))
        {
            print("Hit " + collision.gameObject.name + "!");
        }
    }
}
