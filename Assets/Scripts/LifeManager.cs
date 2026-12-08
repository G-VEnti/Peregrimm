using UnityEngine;

public class LifeManager : MonoBehaviour
{
    public int currentLife;
    public int maxLife;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDmg(int dmg)
    {
        currentLife -= dmg;
    }

    public void HealLife(int healAmount)
    {
        currentLife += healAmount;
    }
}
