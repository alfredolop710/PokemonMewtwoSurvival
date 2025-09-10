using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public int ps;
    private PlayerMovement mewtwo;
    public GameObject dropPrefab1;
    public GameObject dropPrefab2;

    [Header("Movimiento")]
    public float speed;
    public bool pasive;
    public float attackRange;
    public float followRange;
    public float wanderRadius;
    public float wanderInterval;

    private AttackController attack;
    private Rigidbody rb;
    private Animator animation;
    private Vector3 wanderTarget;
    private float wanderTimer;
    // Start is called before the first frame update
    void Start()
    {
        attack = GetComponent<AttackController>();
        rb = GetComponent<Rigidbody>();
        animation = GetComponent<Animator>();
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
            animation.SetBool("isMoving", true);
            rb.MovePosition(newPosition);
            //transform.LookAt(newPosition);
            transform.eulerAngles = Vector3.up * angle;
        }
        else animation.SetBool("isMoving", false);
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

        if (distance >= 200)
        {
            Destroy(gameObject);
        }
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
                animation.SetBool("isMoving", true);
                rb.MovePosition(newPosition);
                //transform.LookAt(newPosition);
                transform.eulerAngles = Vector3.up * angle;
            }
            else animation.SetBool("isMoving", false);
        }
        else if (distance > attackRange)
        {
            // Perseguir al jugador
            Vector3 direction = (mewtwo.transform.position - rb.position).normalized;
            Vector3 newPosition = rb.position + direction * speed * Time.deltaTime;
            animation.SetBool("isMoving", true);
            rb.MovePosition(newPosition);
            transform.LookAt(mewtwo.transform.position);
        }
        else
        {
            // Dentro del rango de ataque (puedes poner lógica de ataque aquí)
            animation.SetBool("isMoving", false);
            rb.velocity = Vector3.zero;
            transform.LookAt(mewtwo.transform.position);
            if (pasive == false) {
                if (attack.CanAttack()) // el enemigo dispara
                {
                    if (ps > 0)
                    {
                        attack.Attack();
                    }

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
            animation.Play("Fight_lost");
            Invoke("InstantiateObject", 1.4f);
            Destroy(gameObject, 1.4f);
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
        int randomIndex1 = Random.Range(0, 2);
        int randomIndex2 = Random.Range(0, 5);
        Vector3 instantiatePosition = new Vector3(0, 0.5f, 0) + transform.position;
        if (randomIndex1 == 0)
        {
            Instantiate(dropPrefab1, instantiatePosition, Quaternion.Euler(Vector3.one));
        }
        if (randomIndex2 == 0)
        {
            Instantiate(dropPrefab2, instantiatePosition, Quaternion.Euler(Vector3.one));
        }
    }
}
