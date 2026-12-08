using UnityEngine;

public class EnemyLife : LifeManager
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentLife = maxLife;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentLife <= 0) Destroy(gameObject);
    }
}
