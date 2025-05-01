using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// class for camera control - zooming, rotating, moving, edge scrolling

public class CameraController : MonoBehaviour
{
    private CameraControlActions cameraActions;
    private InputAction movement;
    private Transform cameraTransform;
    private Camera cameraMain;

    // horizontal movement
    [SerializeField] private float maxSpeed = 5f;
    private float speed;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float damping = 15f;

    // zooming
    [SerializeField] private float stepSize = 2f; // movement per scroll click
    [SerializeField] private float zoomDamping = 7.5f;
    [SerializeField] private float minHeight = 5f;
    [SerializeField] private float maxHeight = 20f;
    [SerializeField] private float zoomSpeed = 2f;

    // rotation
    [SerializeField] private float maxRotationSpeed = 1f;

    // screen edge movement
    [SerializeField] private float edgeTolerance = 0.02f;
    [SerializeField] private bool useScreenEdge = true;

    // position of rig
    private Vector3 targetPosition;

    private float zoomHeight;

    private Vector3 horizontalVelocity;
    private Vector3 lastPosition;

    Vector3 startDrag;

    #region setup

    private void Awake()
    {
        cameraActions = new CameraControlActions();
        cameraTransform = this.GetComponentInChildren<Camera>().transform;
        if (Camera.main)
        {
            cameraMain = Camera.main;
        }
        else
        {
            Debug.LogWarning("No Main Camera found, no camera drag");
        }
    }

    private void OnEnable()
    {
        zoomHeight = cameraTransform.localPosition.y;
        cameraTransform.LookAt(this.transform);

        lastPosition = this.transform.position;
        movement = cameraActions.Camera.Movement;
        cameraActions.Camera.RotateCamera.performed += RotateCamera;
        cameraActions.Camera.ZoomCamera.performed += ZoomCamera;
        cameraActions.Camera.Enable();
    }

    private void OnDisable()
    {
        cameraActions.Camera.RotateCamera.performed -= RotateCamera;
        cameraActions.Camera.ZoomCamera.performed -= ZoomCamera;
        cameraActions.Camera.Disable();
    }

    #endregion

    #region process input

    // process input into movement
    void Update()
    {
        GetKeyboardMovement();

        if (useScreenEdge)
        {
            CheckMouseAtEdge();
        }
        if (cameraMain)
        {
            DragCamera();
        }

        // update record of velocity
        UpdateVelocity();
        // update camera position (zoom)
        UpdateCameraPosition();
        // update height
        UpdateBasePosition();
    }

    private void GetKeyboardMovement()
    {
        Vector3 inputValue = movement.ReadValue<Vector2>().x * GetCameraRight() + movement.ReadValue<Vector2>().y * GetCameraForward();
        inputValue = inputValue.normalized;

        if (inputValue.sqrMagnitude > 0.1f ) // ensure input is valid
        {
            targetPosition += inputValue; // set new target position
        }
    }

    #endregion

    #region movement

    // update record of velocity
    private void UpdateVelocity()
    {
        horizontalVelocity = (this.transform.position - lastPosition)/Time.deltaTime; // calculate current velocity
        horizontalVelocity.y = 0; // remove vert velocity
        lastPosition = this.transform.position;
    }

    // move camera
    private void UpdateBasePosition()
    {
        if (targetPosition.sqrMagnitude > 0.1f) // if input received
        {
            // update speed (increase towards max based on acceleration)
            speed = Mathf.Lerp(speed, maxSpeed, Time.deltaTime * acceleration);
            // update position
            transform.position += targetPosition * speed * Time.deltaTime;
        }
        else // if no input
        {
            // decrease velocity (based on damping value)
            horizontalVelocity = Vector3.Lerp(horizontalVelocity, Vector3.zero, Time.deltaTime * damping);
            // update position
            transform.position += horizontalVelocity * Time.deltaTime;
        }

        // reset target
        targetPosition = Vector3.zero;
    }

    #endregion

    #region middle mouse panning

    // rotate camera
    private void RotateCamera(InputAction.CallbackContext inputValue)
    {
        // if not pressed, end function
        if(!Mouse.current.middleButton.isPressed) return;

        // update transform rotation towards x movement of mouse
        float value = inputValue.ReadValue<Vector2>().x;
        transform.rotation = Quaternion.Euler(0f, value * maxRotationSpeed + transform.rotation.eulerAngles.y, 0f);
    }

    #endregion

    #region zoom

    // update zoom height value
    private void ZoomCamera(InputAction.CallbackContext inputValue)
    {
        // scroll up --> small negative value || scroll down --> small positive value
        float value = -inputValue.ReadValue<Vector2>().y / 100f;

        if(Mathf.Abs(value) > 0.1f) // if input is valid
        {
            zoomHeight = Mathf.Clamp(cameraTransform.localPosition.y + value * stepSize, minHeight, maxHeight);
        }
    }

    // update camera zoom with smooth movement
    private void UpdateCameraPosition()
    {
        // update target based on zoom height
        Vector3 zoomTarget = new Vector3(cameraTransform.localPosition.x, zoomHeight, cameraTransform.localPosition.z);
        // adjust to restrict movement (based on speed)
        zoomTarget -= zoomSpeed * (zoomHeight - cameraTransform.localPosition.y) * Vector3.forward; // multiply by forward vector ensure movement in correct direction
        // lerp for smooth movement
        cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, zoomTarget, Time.deltaTime * zoomDamping);
        cameraTransform.LookAt(this.transform);
    }

    #endregion

    #region edge scrolling

    // check for mouse at edge, target to move camera in that direction
    private void CheckMouseAtEdge()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 moveDirection = Vector3.zero;

        if(mousePosition.x < edgeTolerance * Screen.width)
        {
            moveDirection -= GetCameraRight();
        }
        else if (mousePosition.x > (1f - edgeTolerance) * Screen.width)
        {
            moveDirection += GetCameraRight();
        }

        if (mousePosition.y < edgeTolerance * Screen.height)
        {
            moveDirection -= GetCameraForward();
        }
        else if (mousePosition.y > (1f - edgeTolerance) * Screen.height)
        {
            moveDirection += GetCameraForward();
        }

        targetPosition += moveDirection; // does stack with other input
    }

    #endregion

    #region mouse drag

    // drag camera with RMB
    private void DragCamera()
    {
        // continue if RMB is pressed
        if (!Mouse.current.rightButton.isPressed) return;

        // create plane to receive raycast
        Plane plane = new Plane(Vector3.up, Vector3.zero);
        // create ray from camera towards mouse position
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        //  get distance from camers to play and execute if hit plane
        if(plane.Raycast(ray, out float distance))
        {
            // if RMB was pressed this frame
            if(Mouse.current.rightButton.wasPressedThisFrame)
            {
                // update variable for point at which drag starts
                startDrag = ray.GetPoint(distance);
            }
            else
            {
                // update target to add change in ray position
                targetPosition += startDrag - ray.GetPoint(distance); //can divide here for reduced movement
            }
        }
    }

    #endregion

    private Vector3 GetCameraRight()
    {
        Vector3 right = cameraTransform.right;
        right.y = 0;
        return right;
    }

    private Vector3 GetCameraForward()
    {
        Vector3 forward = cameraTransform.forward;
        forward.y = 0;
        return forward;
    }
}
