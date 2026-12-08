
using UnityEngine;


public class BreakableBehaviour : MonoBehaviour
{
    public GameObject drop;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void DropItem()
    {
        Instantiate(drop, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
