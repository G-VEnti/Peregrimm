using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float detectionDistance = 15f;

    private Rigidbody rb;
    public Transform player;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void FixedUpdate()
    {
        Vector3 dir = player.position - rb.position;
        dir.y = 0f;

        Vector3 movement = Vector3.zero;

        if (dir.magnitude <= detectionDistance && dir.sqrMagnitude > 0.01f)
        {
            movement = dir.normalized * speed;
            rb.MoveRotation(Quaternion.LookRotation(dir));
        }

        movement.y = rb.linearVelocity.y;
        rb.linearVelocity = movement;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionDistance);
    }
}