using UnityEngine;

public class Health : MonoBehaviour
{
    [HideInInspector] public float currentHealth;
    public float maxHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //tanks ALWAYS start at max
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void takeDamage(float amount)
    {
        currentHealth = currentHealth - amount;
        //keep health between 0 and max health
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        //check for death
        if (currentHealth <= 0) 
        { 
            Die();
        }
        Debug.Log("current health : " + currentHealth);
    }
    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (currentHealth <= 0)
        {
            Die();
        }

    }
    public void Die()
    {
        Debug.Log(gameObject.name + " has Died. ");
        Destroy(gameObject);
    }
}
