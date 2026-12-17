using UnityEngine;

public class IronCollectable : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerMaterials>().ironAmount++;
            Destroy(gameObject);
        }
    }
}
