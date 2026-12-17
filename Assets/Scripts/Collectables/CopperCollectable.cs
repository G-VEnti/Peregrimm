using UnityEngine;

public class CopperCollectable : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerMaterials>().copperAmount++;
            Destroy(gameObject);
        }
    }
}
