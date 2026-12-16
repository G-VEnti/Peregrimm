using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    [SerializeField] private Rigidbody rgbBullet;
    [SerializeField] private float thrust = 1.0f;
    [SerializeField] private int bulletDmg = 1;

    private float despawnTime = 3.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rgbBullet = gameObject.GetComponent<Rigidbody>();
        rgbBullet.AddForce(transform.forward * thrust, ForceMode.Impulse);

        Destroy(gameObject, despawnTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyLife>().TakeDmg(bulletDmg);
            Destroy(gameObject);
        }

        if (other != null && other.CompareTag("Breakable"))
        {
            other.GetComponent<BreakableBehaviour>().DropItem();
            Destroy(gameObject);
        }
    }
}
