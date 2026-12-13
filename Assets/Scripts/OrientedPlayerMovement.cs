using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //all stuff needd for camera
    public Transform cameraTransform;
    public Transform orientation;
    public Transform playerObj;
    public Transform player;
  //needed for camera
    Vector3 inputDir;

    public float rotationSpeed = 10f;

    //general movvmenet stuff
    [Header("Movement")]
    public float moveSpeed;

    public float groundDrag;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.drag = groundDrag;
    }

    private void Update()
    {
        MyInput();

    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        //for camera view direciton
        Vector3 viewDir =
            player.position -
            new Vector3(
                cameraTransform.position.x,
                player.position.y,
                cameraTransform.position.z);

        orientation.forward = viewDir.normalized;
        inputDir =
            orientation.forward * verticalInput +
            orientation.right * horizontalInput;

        if (inputDir != Vector3.zero)
        {
            playerObj.forward = Vector3.Slerp(
                playerObj.forward,
                inputDir.normalized,
                Time.deltaTime * rotationSpeed);
        }

    }


    private void MovePlayer()
    {
        moveDirection = inputDir;

        rb.AddForce(
            moveDirection.normalized * moveSpeed * 10f,
            ForceMode.Force);
    }

}

