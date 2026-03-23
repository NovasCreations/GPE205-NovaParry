using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float lifespan;

    public void Start()
    {
        Destroy(gameObject, lifespan);
    }
}
