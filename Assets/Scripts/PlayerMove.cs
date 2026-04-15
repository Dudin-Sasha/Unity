using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEditor.Build;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Vector2 movement;

    public PlayerSettings settings;

    

    [Header("speed")]
    [SerializeField] public float speed = 10f;
    [SerializeField] public float sprintMultiplier = 1.3f;
    [SerializeField] public float sneakMultiplier = 0.7f;
    private float currentSpeed;
    
    [Header("Keys")]
    [SerializeField] private KeyCode sneakKey = KeyCode.LeftControl;
    [SerializeField] private KeyCode sprintKey = KeyCode.LeftShift;



    [Header("Status")]
    public bool isRunning = false;
    public bool isSneak = false;


    // Start is called before the first frame update
    private void Awake() {
        sneakKey = settings.controle.sneakKey;
        sprintKey = settings.controle.runKey;
    }
    void Start()
    {
        //AM = GetComponent<AnimationManager>();
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");


        if (movement.magnitude > 1f) movement.Normalize();

        if (Input.GetKey(sprintKey))
        {
            isRunning = true;
            isSneak = false;

            currentSpeed = speed * sprintMultiplier;
        }
        else if (Input.GetKey(sneakKey))
        {
            isSneak = true;
            isRunning = false;

            currentSpeed = speed * sneakMultiplier;
        }
        else
        {
            isRunning = false;
            isSneak = false;
            
            currentSpeed = speed;
        }
    }

    public void MoveAt(float x, float y) {
        _rb.transform.position = new Vector2(x, y);
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = movement * currentSpeed;
    }



    
}
