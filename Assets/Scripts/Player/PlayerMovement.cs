using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //variables para movimiento
    public CharacterController characterController;
    public float speed =12f;
    public float walkSpeed = 12f;
    public float sprintSpeed = 18f;
    public float crouchspeed = 8f;

    //Asignacion de teclas
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public KeyCode crouchKey = KeyCode.LeftControl;

    //Variables para Gravedad
    private float gravity = -20;
    Vector3 velocity;

    //Variables para comprobar el Suelo
    public Transform groundCheck;
    public float sphereRadius = 0.3f;
    public LayerMask groundMask;
    bool isGrounded;

    //Variables para el salto
    public float jumpHeight = 3f;

    //Estados de movimiento
    public movementState state;
    public enum movementState
    {
        walk,
        sprint,
        air,
        crouch
    }
      


    void Update()
    {
        //Comprobar Suelo
        isGrounded = Physics.CheckSphere(groundCheck.position, sphereRadius, groundMask);
        if (isGrounded && velocity.y < 0) {
            velocity.y = -2f;
        }


        //Movimientos
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;

        characterController.Move(move * speed * Time.deltaTime);

        //sprint
        if (Input.GetKey(sprintKey))
        {
            speed = sprintSpeed;
        }
        else
        {
            speed = walkSpeed;
        }

        //Salto
        if (Input.GetKey(jumpKey) && isGrounded) {
            velocity.y = Mathf.Sqrt(jumpHeight * -2 * gravity);
        }

        //Gravedad
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
        }


    }
    

         
        

