using UnityEngine;

public class PageUnlocker : MonoBehaviour
{
    public int pageIndex;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            if (pageIndex == 0) ManualManager.instance.page4Blocker.SetActive(false);
            if (pageIndex == 1) ManualManager.instance.page5Blocker.SetActive(false);
            Destroy(gameObject);
        }
    }
}
