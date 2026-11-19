using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ANIMM : MonoBehaviour
{

    //INPUT
    InputAction moveAction;
    InputAction sprintAction;

    //Public speeds for movement
    public float sprintMultiplier;
    public float rotatoSpeed;
    public float moveSpeed;

    //Stamina
    public float stamin;

    public Slider staminaBar;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");

        sprintMultiplier = 1.0f;
        stamin = 100.0f;
    }

    void FixedUpdate()
    {
       // Only use when using the physics system
    }

    void OnCollisionEnter(Collision collision)
    {
        //Check to see if the Collider's name is "Chest"
        // if (collision.collider.name == "Swing Dancing")
        // {
        //     //Output the message
        //     Debug.Log("Chest is here!");
        // }

        // Debug.Log(collision.gameObject.name);
    }

    // Update is called once per frame
    void Update()
    {


        Vector2 rawMove = moveAction.ReadValue<Vector2>();
        Vector3 directionals = transform.forward * (rawMove.y * moveSpeed) * sprintMultiplier;

        transform.position += directionals * Time.deltaTime;
        transform.Rotate(new Vector3(0f, (rawMove.x * rotatoSpeed) * Time.deltaTime, 0f));


        // GetComponent<Animator>().SetFloat("forward", moveAction.ReadValue<Vector2>().y);

        if (sprintAction.IsPressed())
        {
            // GetComponent<Animator>().SetFloat("RUN", 1);
            sprintMultiplier = 3.0f;
        }
        else
        {
            // GetComponent<Animator>().SetFloat("RUN", 0);
            sprintMultiplier = 1.0f;
        }

        StaminaBarfunc();
    }


    void StaminaBarfunc()
    {
        stamin -= (0.5f * sprintMultiplier) * Time.deltaTime;

        staminaBar.value = stamin;
    }
}

