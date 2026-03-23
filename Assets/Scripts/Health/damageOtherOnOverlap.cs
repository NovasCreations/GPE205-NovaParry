using UnityEngine;

[RequireComponent (typeof(Collider))]
public class damageOnOtherOnOverlap : MonoBehaviour
{
    public float damageDone;
    private Collider _collider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _collider = GetComponent<Collider>();
        _collider.isTrigger = true;
    }

    public void   OnTriggerEnter(Collider other)
    {
        //get the other objects health component
        Health otherHealth = other.GetComponent<Health>();
        //if it has one:
        if (otherHealth != null)
        {
            otherHealth.takeDamage(damageDone);
            Debug.Log(other.name);

        }
        // Destroy projectile
        Destroy(gameObject);
    }
}
