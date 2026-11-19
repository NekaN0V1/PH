using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class CAM1 : MonoBehaviour
{

    public Transform ball;

    public TransformHandle baa;
    
    InputAction lookAction;
   

    //float twisty;

    Vector3 offsetty;
    Vector3 hi;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offsetty = transform.position - ball.position;
        lookAction = InputSystem.actions.FindAction("Look");
        //twisty = 0;
        
        hi = new Vector3(0f, 0f, 10f);
        transform.Rotate(hi);
    }

    // Update is called once per frame
    void Update()
    {
        //transform.position = ball.position + offsetty;

        //Vector2 rawLook = lookAction.ReadValue<Vector2>();
        Vector3 lookylooky = new Vector3(0f, ball.position.x, 0f);

        //transform.Rotate(ball.position);
        //transform.Rotate(lookylooky);
        transform.LookAt(ball);
    }
}
