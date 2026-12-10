using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ANIMM : MonoBehaviour
{

    public static ANIMM Instance;

    //INPUT
    InputAction moveAction;
    InputAction sprintAction;
    InputAction sarcasmAction;


    [Header("Movevement Variables!")]
    //Public speeds for movement
    public float sprintMultiplier = 1.0f;
    public float rotatoSpeed;
    public float moveSpeed;
    public bool goons;


    [Space(2)]
    [Header("StaminaArea")]
    //Stamina
    public float stamin = 100.0f;
    private float maxStamin = 100.0f;
    public Slider staminaBar;



    [Space(2)]
    [Header("SarcasmArray")]
    //Sarcasm
    public string[] sarcasm;
    int sarcasmCurSize;
    public TextMeshPro dialouge;
    [Tooltip("Should convert properly to actual seconds.")]
    public int diaTimer;
    private int sarcasmTimer = 0;
    private bool meterTween = false;


    private Vector2 rawMove;
    private Vector3 directionals;

    private Rigidbody rb;



    #region Initialization
    void Start()
    {
        InitializeControls();
        InitalizeBar();

        rb = GetComponent<Rigidbody>();

        sarcasmCurSize = sarcasm.Length;
        dialouge.alpha = 0;
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(Instance);
        }
    }

    void InitializeControls()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        sarcasmAction = InputSystem.actions.FindAction("Interact");
    }

    void InitalizeBar()
    {
        staminaBar.minValue = 0;
        staminaBar.maxValue = 100;
        staminaBar.SetDirection(Slider.Direction.LeftToRight, false);
    }

    #endregion
    
    void Update()
    {
        Shmovement();
        Animate();
        StaminaBarfunc();
        SarcasmTime();
    }

    #region Mechanics
    void Shmovement()
    {
        if (goons == false)
        {
            return;
        }

        rawMove = moveAction.ReadValue<Vector2>();
        directionals = transform.forward * rawMove.y + transform.right * rawMove.x;
        directionals *= moveSpeed * sprintMultiplier;
        
        //transform.forward * (rawMove.y * moveSpeed) * sprintMultiplier;

        // transform.position += directionals * Time.deltaTime;
        // transform.Rotate(new Vector3(0f, (rawMove.x * rotatoSpeed) * Time.deltaTime, 0f));


    }

    void FixedUpdate()
    {
        Vector3 v = new Vector3(directionals.x, rb.linearVelocity.y, directionals.z);

        rb.AddForce(v - rb.linearVelocity, ForceMode.VelocityChange);
        rb.angularVelocity = new Vector3(0f, rawMove.x * rotatoSpeed, 0f);
        
    }

    void Animate()
    {
        if (moveAction.IsPressed())
        {
            GetComponent<Animator>().SetBool("walking", true);
        }
        else
        {
            GetComponent<Animator>().SetBool("walking", false);
        }

        if (sprintAction.IsPressed())
        {
            GetComponent<Animator>().SetBool("running", true);
            sprintMultiplier = 1.5f;
        }
        else
        {
            GetComponent<Animator>().SetBool("running", false);
            sprintMultiplier = 1.0f;
        }
    }

    void StaminaBarfunc()
    {
        stamin -= (0.5f * sprintMultiplier) * Time.deltaTime;

        if (meterTween == false)
        {
            staminaBar.value = stamin;
        }
        //staminaBar.value = Mathf.Lerp(staminaBar.value, stamin, 20);
    }



    void SarcasmTime()
    {

        if (sarcasmAction.WasPressedThisFrame())
        {
            dialouge.SetText(sarcasm[UnityEngine.Random.Range(0, sarcasmCurSize)]);
            dialouge.alpha = 255;
            sarcasmTimer = diaTimer * 60;
            stamin += 20;
            stamin = Mathf.Clamp(stamin, 0f, maxStamin);
            StartCoroutine("StaminaBarTween");
        }

        if (sarcasmTimer > 0)
        {
            sarcasmTimer -= 1;
        }

        if (sarcasmTimer <= 0 & dialouge.alpha != 0)
        {
            dialouge.alpha -= 1;
        }
    }

    #endregion

    #region Coroutineys
    IEnumerator StaminaBarTween()
    {
        // Debug.Log("Kiss the my ass");
        // yield return new WaitForSeconds(2f);
        // Debug.Log("Kiss the my ass again");
        float elapsedTime = 0f;
        float duration = 1f;

        float start = staminaBar.value;
        float end = stamin;
        //float _x = start;
        meterTween = true;

        while (elapsedTime < duration)
        {
            float time = elapsedTime / duration;
            staminaBar.value = Mathf.Lerp(start, end, time);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        staminaBar.value = end;
        meterTween = false;


    }
    #endregion
}

