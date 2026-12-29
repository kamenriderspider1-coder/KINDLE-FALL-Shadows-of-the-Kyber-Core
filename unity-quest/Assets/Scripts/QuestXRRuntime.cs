using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR;
using UnityEngine.XR.Hands;

/// <summary>
/// Runtime Quest rig and input bridge. Uses Unity XR InputDevices so the same
/// action layer can run on Quest 2, Pro, 3 and 3S without vendor-specific button APIs.
/// </summary>
public sealed class QuestXRRuntime : MonoBehaviour
{
    [Header("Rig")]
    public Transform rigRoot;
    public Camera headCamera;
    public Transform leftController;
    public Transform rightController;
    public LineRenderer leftRay;
    public LineRenderer rightRay;
    public float moveSpeed = 2.0f;
    public float sprintMultiplier = 1.65f;
    public float turnDegreesPerSecond = 100f;
    public float rayDistance = 8f;
    public float grabDistance = 2.2f;

    [Header("Events")]
    public UnityEvent onConfirm = new UnityEvent();
    public UnityEvent onForce = new UnityEvent();
    public UnityEvent onSaberToggle = new UnityEvent();
    public UnityEvent onJump = new UnityEvent();
    public UnityEvent onCharacterMenu = new UnityEvent();
    public UnityEvent onMapMenu = new UnityEvent();
    public UnityEvent onLeftGrab = new UnityEvent();
    public UnityEvent onRightGrab = new UnityEvent();

    readonly List<XRHandSubsystem> handSubsystems = new List<XRHandSubsystem>();
    InputDevice head, left, right;
    bool lastA, lastB, lastX, lastY, lastLeftGrip, lastRightGrip, lastLeftTrigger, lastRightTrigger;
    bool leftPinchWasDown, rightPinchWasDown;
    GameObject leftHeld, rightHeld;
    Vector2 leftAxis, rightAxis;
    bool sprint;
    CharacterController characterController;
    float verticalVelocity;
    bool jumpRequested;

    void Awake()
    {
        if (rigRoot == null) rigRoot = transform;
        characterController = rigRoot.GetComponent<CharacterController>();
        if (characterController == null) characterController = rigRoot.gameObject.AddComponent<CharacterController>();
        characterController.height = 1.8f;
        characterController.radius = 0.25f;
        characterController.center = new Vector3(0, 0.9f, 0);
        characterController.stepOffset = 0.3f;
        if (headCamera == null)
        {
            var cameraObject = new GameObject("Quest Head Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(rigRoot, false);
            headCamera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            cameraObject.transform.localPosition = new Vector3(0, 1.65f, 0);
        }
        CreateControllerAnchor(ref leftController, "Left Controller", new Color(0.2f,0.8f,1f));
        CreateControllerAnchor(ref rightController, "Right Controller", new Color(0.2f,1f,0.65f));
        RefreshDevices();
        SubsystemManager.GetSubsystems(handSubsystems);
    }

    void OnEnable() { RefreshDevices(); }
    void Update()
    {
        if (!head.isValid || !left.isValid || !right.isValid) RefreshDevices();
        UpdateHeadPose();
        UpdateControllerPose(left, leftController);
        UpdateControllerPose(right, rightController);
        ReadControllerInput();
        UpdateHandInput();
        MoveRig();
        UpdateRay(leftController, leftRay, left, ref lastLeftTrigger);
        UpdateRay(rightController, rightRay, right, ref lastRightTrigger);
        HandleControllerActions();
    }

    void RefreshDevices()
    {
        head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
        left = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        right = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        handSubsystems.Clear();
        SubsystemManager.GetSubsystems(handSubsystems);
    }

    void UpdateHeadPose()
    {
        if (!head.isValid || headCamera == null) return;
        if (head.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 p))
            headCamera.transform.localPosition = p;
        if (head.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion q))
            headCamera.transform.localRotation = q;
    }

    static void UpdateControllerPose(InputDevice device, Transform target)
    {
        if (target == null || !device.isValid) return;
        if (device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 p)) target.localPosition = p;
        if (device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion q)) target.localRotation = q;
    }

    void ReadControllerInput()
    {
        ReadAxis(left, CommonUsages.primary2DAxis, out leftAxis);
        ReadAxis(right, CommonUsages.primary2DAxis, out rightAxis);
        sprint = left.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool stickClick) && stickClick;
    }

    static void ReadAxis(InputDevice device, InputFeatureUsage<Vector2> usage, out Vector2 value)
    {
        value = Vector2.zero;
        if (device.isValid) device.TryGetFeatureValue(usage, out value);
    }

    void MoveRig()
    {
        if (rigRoot == null || headCamera == null) return;
        Vector3 forward = Vector3.ProjectOnPlane(headCamera.transform.forward, Vector3.up).normalized;
        Vector3 rightDir = Vector3.ProjectOnPlane(headCamera.transform.right, Vector3.up).normalized;
        float speed = moveSpeed * (sprint ? sprintMultiplier : 1f);
        Vector3 horizontal = (forward * leftAxis.y + rightDir * leftAxis.x) * speed;
        if (characterController != null && characterController.enabled)
        {
            if (characterController.isGrounded && verticalVelocity < 0f) verticalVelocity = -1f;
            if (jumpRequested && characterController.isGrounded) verticalVelocity = 4.8f;
            verticalVelocity += Physics.gravity.y * Time.deltaTime;
            characterController.Move((horizontal + Vector3.up * verticalVelocity) * Time.deltaTime);
        }
        else rigRoot.position += horizontal * Time.deltaTime;
        jumpRequested = false;
        rigRoot.Rotate(Vector3.up, rightAxis.x * turnDegreesPerSecond * Time.deltaTime, Space.World);
    }
    void HandleControllerActions()
    {
        bool a = ReadButton(right, CommonUsages.primaryButton);
        bool b = ReadButton(right, CommonUsages.secondaryButton);
        bool x = ReadButton(left, CommonUsages.primaryButton);
        bool y = ReadButton(left, CommonUsages.secondaryButton);
        bool lg = ReadButton(left, CommonUsages.gripButton);
        bool rg = ReadButton(right, CommonUsages.gripButton);

        if (a && !lastA) { onForce.Invoke(); }
        if (b && !lastB) { jumpRequested = true; onJump.Invoke(); }
        if (x && !lastX) { onSaberToggle.Invoke(); onCharacterMenu.Invoke(); }
        if (y && !lastY) onMapMenu.Invoke();
        if (lg && !lastLeftGrip) { TryGrab(leftController, ref leftHeld); onLeftGrab.Invoke(); }
        if (!lg && lastLeftGrip) Release(ref leftHeld);
        if (rg && !lastRightGrip) { TryGrab(rightController, ref rightHeld); onRightGrab.Invoke(); }
        if (!rg && lastRightGrip) Release(ref rightHeld);

        lastA=a; lastB=b; lastX=x; lastY=y; lastLeftGrip=lg; lastRightGrip=rg;
    }

    void InteractAlongRay(Transform origin)
    {
        if (origin == null) return;
        if (Physics.Raycast(origin.position, origin.forward, out RaycastHit hit, rayDistance))
        {
            var interactable = hit.collider.GetComponentInParent<QuestWorldInteractable>();
            if (interactable != null) interactable.Interact();
        }
    }
    static bool ReadButton(InputDevice device, InputFeatureUsage<bool> usage)
    {
        return device.isValid && device.TryGetFeatureValue(usage, out bool value) && value;
    }

    void TryGrab(Transform hand, ref GameObject held)
    {
        if (hand == null) return;
        if (Physics.SphereCast(hand.position, 0.12f, hand.forward, out RaycastHit hit, grabDistance))
        {
            Rigidbody body = hit.rigidbody;
            if (body == null) body = hit.collider.GetComponentInParent<Rigidbody>();
            if (body != null)
            {
                held = body.gameObject;
                body.isKinematic = true;
                held.transform.SetParent(hand, true);
            }
        }
    }

    static void Release(ref GameObject held)
    {
        if (held == null) return;
        held.transform.SetParent(null, true);
        Rigidbody body = held.GetComponent<Rigidbody>();
        if (body != null) { body.isKinematic = false; body.useGravity = true; }
        held = null;
    }

    void UpdateHandInput()
    {
        if (handSubsystems.Count == 0) return;
        foreach (var subsystem in handSubsystems)
        {
            if (subsystem == null || !subsystem.running) continue;
            CheckHandPinch(subsystem.leftHand, ref leftPinchWasDown);
            CheckHandPinch(subsystem.rightHand, ref rightPinchWasDown);
        }
    }

    void CheckHandPinch(XRHand hand, ref bool wasDown)
    {
        if (!hand.isTracked) { wasDown=false; return; }
        XRHandJoint thumb = hand.GetJoint(XRHandJointID.ThumbTip);
        XRHandJoint index = hand.GetJoint(XRHandJointID.IndexTip);
        if (!thumb.TryGetPose(out Pose thumbPose) || !index.TryGetPose(out Pose indexPose)) return;
        bool pinching = Vector3.Distance(thumbPose.position, indexPose.position) < 0.028f;
        if (pinching && !wasDown)
        {
            Ray ray = new Ray(indexPose.position, indexPose.rotation * Vector3.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
            {
                var interactable = hit.collider.GetComponentInParent<QuestWorldInteractable>();
                if (interactable != null) interactable.Interact();
            }
        }
        wasDown = pinching;
    }

    void UpdateRay(Transform origin, LineRenderer line, InputDevice device, ref bool lastTrigger)
    {
        if (line == null || origin == null) return;
        line.enabled = true;
        line.SetPosition(0, origin.position);
        Vector3 end = origin.position + origin.forward * rayDistance;
        if (Physics.Raycast(origin.position, origin.forward, out RaycastHit hit, rayDistance))
        {
            end = hit.point;
            bool trigger = ReadButton(device, CommonUsages.triggerButton);
            if (trigger && !lastTrigger)
            {
                var interactable = hit.collider.GetComponentInParent<QuestWorldInteractable>();
                if (interactable != null) interactable.Interact();
            }
            lastTrigger = trigger;
        }
        line.SetPosition(1, end);
        if (!Physics.Raycast(origin.position, origin.forward, rayDistance, Physics.DefaultRaycastLayers)) lastTrigger = ReadButton(device, CommonUsages.triggerButton);
    }

    void CreateControllerAnchor(ref Transform anchor, string objectName, Color color)
    {
        if (anchor == null)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(rigRoot, false);
            anchor = go.transform;
        }
        var lineObject = new GameObject(objectName + " Ray");
        lineObject.transform.SetParent(anchor, false);
        var line = lineObject.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.startWidth = 0.008f;
        line.endWidth = 0.002f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = color;
        line.endColor = new Color(color.r,color.g,color.b,0.12f);
        if (objectName.StartsWith("Left")) leftRay = line; else rightRay = line;
    }
}
