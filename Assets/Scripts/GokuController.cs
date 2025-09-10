using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GokuController : MonoBehaviour
{
    public int ps;
    private PlayerMovement mewtwo;
    public GameObject dropPrefab;

    [Header("Movimiento")]
    public float speed;
    public bool pasive;
    public float attackRange;
    public float followRange;
    public float wanderRadius;
    public float wanderInterval;

    private GokuAttackController attack;
    private Rigidbody rb;
    private Vector3 wanderTarget;
    private float wanderTimer;
    // Start is called before the first frame update
    void Start()
    {
        attack = GetComponent<GokuAttackController>();
        rb = GetComponent<Rigidbody>();
        mewtwo = FindObjectOfType<PlayerMovement>();
        wanderTarget = transform.position;
        transform.eulerAngles = new Vector3(0f, transform.eulerAngles.y, transform.eulerAngles.z);

        // Movimiento aleatorio
        wanderTimer -= Time.deltaTime;
        if (wanderTimer <= 0f)
        {
            wanderTarget = GetRandomWanderPoint();
            wanderTimer = wanderInterval;
        }

        // Moverse hacia el punto aleatorio
        Vector3 wanderDir = (wanderTarget - rb.position).normalized;
        Vector3 newPosition = rb.position + wanderDir * speed * Time.deltaTime;
        float angle = Mathf.Atan2(wanderDir.x, wanderDir.z) * Mathf.Rad2Deg;
        float distanceTarget = Vector3.Distance(rb.position, wanderTarget);
        if (distanceTarget >= 1f)
        {
            rb.MovePosition(newPosition);
            //transform.LookAt(newPosition);
            transform.eulerAngles = Vector3.up * angle;
        }
        wanderTimer = wanderInterval;
    }
    private void Update()
    {
        /*Vector3 direction = (mewtwo.position - rb.position).normalized;
        Vector3 newPosition = rb.position + direction * speed * Time.deltaTime;
        float distance = Vector3.Distance(rb.position, mewtwo.position);
        if (distance > attackRange)
        {
            if (distance > followRange)
            {
                rb.velocity = Vector3.zero;
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, 0f, transform.eulerAngles.z);
            }
            else if (distance < followRange)
            {
                rb.MovePosition(newPosition);
                //transform.position += direction * speed * Time.deltaTime;
                transform.LookAt(mewtwo.position);
                //transform.eulerAngles = Vector3.up * angulo;
            }
        }*/
        float distance = Vector3.Distance(rb.position, mewtwo.transform.position);
        

        if (distance > followRange)
        {
            transform.eulerAngles = new Vector3(0f, transform.eulerAngles.y, transform.eulerAngles.z);

            // Movimiento aleatorio
            wanderTimer -= Time.deltaTime;
            if (wanderTimer <= 0f)
            {
                wanderTarget = GetRandomWanderPoint();
                wanderTimer = wanderInterval;
            }

            // Moverse hacia el punto aleatorio
            Vector3 wanderDir = (wanderTarget - rb.position).normalized;
            Vector3 newPosition = rb.position + wanderDir * speed * Time.deltaTime;
            float angle = Mathf.Atan2(wanderDir.x, wanderDir.z) * Mathf.Rad2Deg;
            float distanceTarget = Vector3.Distance(rb.position, wanderTarget);
            if (distanceTarget >= 1f)
            {
                rb.MovePosition(newPosition);
                //transform.LookAt(newPosition);
                transform.eulerAngles = Vector3.up * angle;
            }
        }
        else if (distance > attackRange)
        {
            // Perseguir al jugador
            Vector3 direction = (mewtwo.transform.position - rb.position).normalized;
            Vector3 newPosition = rb.position + direction * speed * Time.deltaTime;
            rb.MovePosition(newPosition);
            transform.LookAt(mewtwo.transform.position);
        }
        else
        {
            // Dentro del rango de ataque (puedes poner lógica de ataque aquí)
            rb.velocity = Vector3.zero;
            transform.LookAt(mewtwo.transform.position);
            if (attack.CanAttack()) // el enemigo dispara
            {
                if (ps > 0)
                {
                    attack.Attack();
                }

            }
            
        }

        /*if (distance < attackRange) // En el caso de que este a una distancia igual al de rango de ataque
        {
            transform.LookAt(mewtwo.position);
            if (attack.CanAttack()) // el enemigo dispara
                attack.Attack();
        }*/
    }

    public void DamagePsEnemy(int quantity)
    {
        ps -= quantity;
        if (ps <= 0)
        {
            Invoke("InstantiateObject", 0);
            Destroy(gameObject);
        }
    }
    Vector3 GetRandomWanderPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        if (rb.useGravity == false) {
            randomDirection.y = Random.Range(-wanderRadius, wanderRadius); // Opcional: control altura
        }
        else
        {
            randomDirection.y = 0;
        }
        return transform.position + randomDirection;
    }
    public void InstantiateObject()
    {
        Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + transform.position;
        Instantiate(dropPrefab, instantiatePosition, Quaternion.Euler(Vector3.one));
    }
}
