using UnityEngine;

public class ContactDmg : MonoBehaviour
{
    private int dmg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dmg = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerLife>().TakeDmg(dmg);
            other.gameObject.GetComponent<PlayerLife>().DrawLifeSprites();
        }
    }
}
