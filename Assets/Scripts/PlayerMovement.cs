using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody playerRB;
    private Animator animator;
    private float movementX;
    private float movementY;
    private float movementY2;
    public float speed = 7f;
    private bool isRunning = false;
    private bool firstPerson = false;
    public new Transform camera;

    public bool canLook = true;
    private AttackController attack;
    private IndicatorsController indicator;
    private InventoryController inventoryController;
    public GameObject runningImage;
    private float heightDamageTime;

    // Start is called before the first frame update
    void Start()
    {
        playerRB = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        animator.SetFloat("speed", speed);
        attack = GetComponent<AttackController>();
        indicator = GetComponent<IndicatorsController>();
        inventoryController = GetComponent<InventoryController>();
        runningImage.GetComponent<Image>().enabled = false;
        heightDamageTime = Time.time;
    }
    /*private void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();

        movementX = movementVector.x;
        movementY = movementVector.y;
    }*/
    public void OnMove(InputAction.CallbackContext movementValue)
    {
        Vector2 movementVector = movementValue.ReadValue<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }
    public void OnChangeSpeed(InputAction.CallbackContext movementValue)
    {
        ChangeSpeed();
    }
    public void OnGoUpDown(InputAction.CallbackContext movementValue)
    {
        Vector3 movementVector = movementValue.ReadValue<Vector3>();
        movementY2 = movementVector.y;
        
    }
    public void OnFire(InputAction.CallbackContext movementValue)
    {
        if (canLook == true && Time.timeScale == 1f)
        {
            if (attack.CanAttack())
            {
                attack.Attack();
            }
        }
    }
    public void OnFire2(InputAction.CallbackContext movementValue)
    {
        if (canLook == true && Time.timeScale == 1f)
        {
            if (attack.CanAttack())
            {
                attack.Attack2();
            }
        }
    }

    public void OnChangeView(InputAction.CallbackContext movementValue)
    {
        firstPerson = !firstPerson;
    }
    private void Update()
    {
        if (inventoryController.usePreventIce == false)
        {
            if (transform.position.y >= 110)
            {
                if (Time.time - heightDamageTime >= 2f)
                {
                    heightDamageTime = Time.time;
                    indicator.ProduceDamage(10);
                }
            }
        }
        //transform.Translate(Vector3.up * movementY2 * 5 * Time.deltaTime);
        /*if (Input.GetKey(KeyCode.Space))
        {
            transform.Translate(Vector3.up * 5 * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            transform.Translate(Vector3.down * 5 * Time.deltaTime);
        }
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            ChangeSpeed();
        }
        if (Input.GetKeyDown(KeyCode.F5))
        {
            firstPerson = !firstPerson;
        }*/
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (canLook == true && Time.timeScale == 1f) 
        {
            transform.Translate(Vector3.up * movementY2 * 0.2f);
            Vector3 movement = new Vector3(movementX, 0.0f, movementY);
            if (movementX != 0 || movementY != 0)
            {
                animator.SetBool("isMoving", true);
                if (!firstPerson)
                {
                    Vector3 forward = camera.forward;
                    forward.y = 0;
                    forward.Normalize();

                    Vector3 right = camera.right;
                    right.y = 0;
                    right.Normalize();

                    Vector3 direction = forward * movementY + right * movementX;
                    movement = direction * speed;
                    playerRB.AddForce(movement);
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movement), 0.2f);
                }
                else
                {
                    Vector3 direction = transform.right * movementX * speed + transform.forward * movementY * speed;
                    movement.y = playerRB.velocity.y;
                    playerRB.velocity = direction;
                }


            }
            else
            {
                playerRB.velocity = Vector3.zero;
                animator.SetBool("isMoving", false);
            }
        }
        else
        {
            playerRB.velocity = Vector3.zero;
            animator.SetBool("isMoving", false);
        }

    }
    public void ChangeSpeed()
    {
        if (indicator.sleep.actualValue > 0.0f)
        {
            if (isRunning)
            {
                speed = 7;
                animator.SetFloat("speed", speed);
                runningImage.GetComponent<Image>().enabled = false;
            }
            else
            {
                speed = 12;
                animator.SetFloat("speed", speed);
                runningImage.GetComponent<Image>().enabled = true;
            }
            isRunning = !isRunning; 
        }
    }

    public void OnOffCursor(bool value)
    {
        Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
        //Time.timeScale = value ? 0 : 1;
        canLook = !value;
    }
}
