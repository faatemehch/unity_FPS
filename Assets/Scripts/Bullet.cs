using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            // print("Hit " + collision.gameObject.name + "!");
            CreateBulletImpactEffect(collision);
            Destroy(gameObject);
            // Destroy(collision.gameObject, .5f);
        }
        else if(collision.gameObject.CompareTag("Wall"))
        {
            // print("Hit " + collision.gameObject.name + "!");
            CreateBulletImpactEffect(collision);
        }
         if (collision.gameObject.CompareTag("Beer"))
        {
            Debug.Log("Hit a beer bottle");
            collision.gameObject.GetComponent<BeerBottle>().Shatter();
        }
    }
    void CreateBulletImpactEffect(Collision collision)
    {
        ContactPoint contact = collision.contacts[0];
        GameObject hole = Instantiate(
            GlobalReferences.Instance.bulletImpactEffectPrefab, 
            contact.point,
            Quaternion.LookRotation(contact.normal)
        );
        hole.transform.SetParent(collision.gameObject.transform);
    }
}
