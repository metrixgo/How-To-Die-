using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerState
{
    Idle,
    Walk,
    Sprint,
    CrouchIdle,
    CrouchWalk,
}

public enum SurfaceType
{
    DirtyGround,
    Grass,
    Gravel,
    Leaves,
    Metal,
    Mud,
    Rock,
    Sand,
    Snow,
    Tile,
    Water,
    Wood,
}

[System.Serializable]
public class SurfaceSound
{
    public SurfaceType SurfaceTag;
    public AudioClip[] WalkSounds;
    public AudioClip[] SprintSounds;
}

[System.Serializable]
public class PlayerCanDo
{
    public bool Look = true;
    public bool Move = true;
    public bool Sprint = true;
    public bool Jump = true;
    public bool Crouch = true;
    public bool Interact = true;
}

public class PlayerController : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform playerCam;
    [SerializeField] private Transform playerBody;
    [SerializeField] private GameObject focus;

    [Header("Layers")]
    [SerializeField] private LayerMask ignoreLayer;

    [Header("Footstep Sounds")]
    [SerializeField] private SurfaceSound[] surfaceSounds;

    [Header("Swim")]
    [SerializeField] private bool canSwim = false;
    [SerializeField] private GameObject swimPlayer;
    private float waterHeight = -0.1f;

    [Header("Flashlight")]
    [SerializeField] private Light flashlight;
    [SerializeField] private AudioSource flAd;

    private AudioSource playerAd;

    private CharacterController controller;

    private CinemachinePanTilt camPanTilt;
    private CinemachineBasicMultiChannelPerlin camBob;
    private CinemachineInputAxisController camController;
    private InputAxisControllerBase<CinemachineInputAxisController.Reader>.Controller camX;
    private InputAxisControllerBase<CinemachineInputAxisController.Reader>.Controller camY;

    private Interactable curItem;
    private Interactable newItem;

    private GameInput input;

    private InputAction moveAction;
    private InputAction sprintAction;
    private InputAction jumpAction;
    private InputAction crouchAction;
    private InputAction interactAction;

    private Vector2 moveInput = Vector2.zero;
    private bool sprintInput = false;
    private bool jumpInput = false;
    private bool crouchInput = false;
    private bool interactInput = false;

    private Vector3 move = Vector3.zero;

    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float crouchSpeed = 1.5f;

    private float curSpeed = 0f;

    private float camHeight = 1.75f;
    private float standHeight = 2f;
    private float crouchHeight = 1f;
    private float standCamHeight = 1.75f;
    private float crouchCamHeight = 0.9f;
    private float crouchProgress = 0f;

    private float jumpStrength = 6f;
    private float gravity = -12f;
    private float groundGravity = -2f;

    public float reachRange = 1.5f;
    private float sensitivity = 30f;

    public PlayerCanDo CanDo = new PlayerCanDo();

    public bool isCrouched { get; private set; } = false;

    private float velocityY = -1f;

    private PlayerState state = PlayerState.Idle;

    private float stepT = 0f;

    float[] bobAmplitudes = { 0.08f, 0.15f, 0.3f, 0.05f, 0.12f };
    float[] bobFrequencies = { 0.08f, 0.15f, 0.3f, 0.05f, 0.12f };
    float curBobAmplitude = 0.08f;
    float curBobFrequency = 0.08f;
    float[] bobSpeeds = { 0.6f, 4f, 8f, 0.6f, 3f };

    float transitionSpeed = 7f;

    private void Awake()
    {
        playerAd = GetComponent<AudioSource>();
        controller = GetComponent<CharacterController>();
        camPanTilt = playerCam.GetComponent<CinemachinePanTilt>();
        camBob = playerCam.GetComponent<CinemachineBasicMultiChannelPerlin>();
        camController = playerCam.GetComponent<CinemachineInputAxisController>();

        foreach (InputAxisControllerBase<CinemachineInputAxisController.Reader>.Controller controller in camController.Controllers)
        {
            if (controller.Name == "Look X (Pan)") camX = controller;
            else if (controller.Name == "Look Y (Tilt)") camY = controller;
            else Debug.LogError("Unknown Cinemachine Controller Name: " + controller.Name);
        }

        input = new GameInput();
        moveAction = input.Player.Move;
        sprintAction = input.Player.Sprint;
        jumpAction = input.Player.Jump;
        crouchAction = input.Player.Crouch;
        interactAction = input.Player.Interact;
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
        if (curItem != null) curItem.SetFocused(false);
        newItem = null;
        curItem = null;
    }

    private void Update()
    {
        UpdateSensitivity();

        if (GameManager.Instance.InCutScene) return;

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame && flashlight != null && !flAd.isPlaying)
        {
            flashlight.enabled = !flashlight.enabled;
            flAd.Play();
        }

        GetInput();
        UpdateState();
        CameraBobbing();

        HandleMove();
        HandleJump();
        HandleCrouch();
        HandleInteractions();

        MovePlayer();
        FootstepSounds();

        if (canSwim && playerCam.position.y < waterHeight)
        {
            swimPlayer.SetActive(true);
            swimPlayer.transform.parent = null;
            gameObject.SetActive(false);
        }
    }

    private void GetInput()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        sprintInput = sprintAction.IsPressed();
        jumpInput = jumpAction.IsPressed();
        crouchInput = crouchAction.IsPressed();
        interactInput = interactAction.WasPressedThisFrame();
    }

    private void UpdateState()
    {
        if (moveInput.magnitude > 0.01f && CanDo.Move)
        {
            if (isCrouched) state = PlayerState.CrouchWalk;
            else if (sprintInput && CanDo.Sprint) state = PlayerState.Sprint;
            else state = PlayerState.Walk;
        }
        else
        {
            if (isCrouched) state = PlayerState.CrouchIdle;
            else state = PlayerState.Idle;
        }
    }

    private void UpdateSensitivity()
    {
        sensitivity = (CanDo.Look && !GameManager.Instance.InCutScene) ? 10f : 0;
        camX.Input.Gain = sensitivity;
        camY.Input.Gain = -sensitivity;
    }

    private void CameraBobbing()
    {
        int curState = (controller.isGrounded) ? (int)state : (int)PlayerState.Idle;

        float bobAmplitude = bobAmplitudes[curState];
        float bobFrequency = bobFrequencies[curState];

        curBobAmplitude = Mathf.Lerp(curBobAmplitude, bobAmplitude, Time.deltaTime * transitionSpeed);
        curBobFrequency = Mathf.Lerp(curBobFrequency, bobFrequency, Time.deltaTime * transitionSpeed);

        camBob.AmplitudeGain = curBobAmplitude;
        camBob.FrequencyGain = curBobFrequency;
    }

    private void HandleMove()
    {
        if (CanDo.Move)
        {
            curSpeed = Mathf.Lerp((state == PlayerState.Sprint ? sprintSpeed : walkSpeed), crouchSpeed, crouchProgress);

            Quaternion yRot = Quaternion.Euler(0f, playerCam.eulerAngles.y, 0f);
            Vector3 camForward = yRot * Vector3.forward;
            Vector3 camRight = yRot * Vector3.right;

            move = (camRight * moveInput.x + camForward * moveInput.y).normalized * curSpeed;
        }
        else
        {
            move = Vector2.zero;
        }
    }

    private void HandleJump()
    {
        if (controller.isGrounded) velocityY = groundGravity;
        else velocityY += gravity * Time.deltaTime;

        if (controller.isGrounded && jumpInput && crouchProgress < 0.1f && CanDo.Jump)
            velocityY = jumpStrength;
    }

    private void HandleCrouch()
    {
        bool hasCeiling = Physics.CheckCapsule(
                    transform.position + Vector3.up * controller.radius,
                    transform.position + Vector3.up * (standHeight - controller.radius),
                    controller.radius,
                    ~ignoreLayer
                );

        if (hasCeiling && isCrouched && !crouchInput)
            isCrouched = true;
        else if (crouchInput && controller.isGrounded && CanDo.Crouch)
            isCrouched = true;
        else if (!crouchInput || !CanDo.Crouch)
            isCrouched = false;

        float goalProgress = isCrouched ? 1f : 0f;
        crouchProgress = Mathf.Lerp(crouchProgress, goalProgress, Time.deltaTime * transitionSpeed);
        controller.height = isCrouched ? crouchHeight : standHeight;
        controller.center = Vector3.up * controller.height * 0.5f;

        float visualHeight = Mathf.Lerp(standHeight, crouchHeight, crouchProgress);
        Vector3 visualCenter = Vector3.up * visualHeight * 0.5f;
        playerBody.localScale = new Vector3(controller.radius * 2f, visualHeight * 0.5f, controller.radius * 2f) * 1.1f;
        playerBody.localPosition = visualCenter;

        camHeight = Mathf.Lerp(standCamHeight, crouchCamHeight, crouchProgress);
        playerCam.transform.localPosition = Vector3.up * camHeight;
    }

    private void HandleInteractions()
    {
        if (CanDo.Interact &&
            Physics.Raycast(playerCam.position, playerCam.forward, out RaycastHit hit, reachRange, ~ignoreLayer))
        {
            newItem = hit.collider.GetComponentInParent<Interactable>();

            if (newItem == null || !newItem.enabled || !focus.activeSelf)
            {
                if (curItem != null) curItem.SetFocused(false);

                curItem = null;
            }
            else
            {
                if (curItem != null && curItem != newItem)
                    curItem.SetFocused(false);

                curItem = newItem;

                if (curItem != null)
                    curItem.SetFocused(true);
            }
        }
        else
        {
            if (curItem != null) curItem.SetFocused(false);
            newItem = null;
            curItem = null;
        }

        if (interactInput && curItem != null)
            curItem.Interact();
    }

    private void MovePlayer()
    {
        if (!gameObject.activeInHierarchy) return;
        CollisionFlags flags = controller.Move((move + Vector3.up * velocityY) * Time.deltaTime);
        if ((flags & CollisionFlags.Above) != 0 && velocityY > 0f) velocityY = groundGravity;
    }

    private void FootstepSounds()
    {
        stepT = Mathf.Clamp(stepT - Time.deltaTime, 0f, Mathf.PI / bobSpeeds[(int)state]);

        if (!controller.isGrounded || state == PlayerState.Idle || state == PlayerState.CrouchIdle || stepT > 0) return;

        stepT = Mathf.PI / bobSpeeds[(int)state];

        if (Physics.SphereCast(transform.position + transform.up * controller.radius,
            controller.radius, -transform.up, out RaycastHit hit, controller.radius * 0.5f, ~ignoreLayer))
        {
            string surfaceTag = hit.collider.tag;
            foreach (SurfaceSound surfaceSound in surfaceSounds)
            {
                if (surfaceSound.SurfaceTag.ToString() == surfaceTag)
                {
                    if (state == PlayerState.Sprint)
                        playerAd.PlayOneShot(surfaceSound.SprintSounds[Random.Range(0, surfaceSound.SprintSounds.Length)]);
                    else
                        playerAd.PlayOneShot(surfaceSound.WalkSounds[Random.Range(0, surfaceSound.WalkSounds.Length)]);

                    break;
                }
            }
        }
    }

    public void Move(Vector3 dir)
    {
        controller.enabled = false;
        transform.position += dir;
        controller.enabled = true;
    }

    public void SetPosition(Vector3 pos)
    {
        controller.enabled = false;
        transform.position = pos;
        controller.enabled = true;
    }

    public void LookAt(Vector3 position, float l)
    {
        Quaternion rotation = Quaternion.LookRotation(position - playerCam.position);

        StartCoroutine(TurnTo(rotation, l));
    }

    private IEnumerator TurnTo(Quaternion goal, float l)
    {
        float startX = camPanTilt.TiltAxis.Value;
        float startY = camPanTilt.PanAxis.Value;
        float endX = goal.eulerAngles.x;
        float endY = goal.eulerAngles.y;

        float t = 0;
        while (t < l)
        {
            camPanTilt.TiltAxis.Value = Mathf.LerpAngle(startX, endX, t / l);
            camPanTilt.PanAxis.Value = Mathf.LerpAngle(startY, endY, t / l);
            t += Time.deltaTime;
            yield return null;
        }

        camPanTilt.TiltAxis.Value = Mathf.LerpAngle(startX, endX, t / l);
        camPanTilt.PanAxis.Value = Mathf.LerpAngle(startY, endY, t / l);
    }

    public void CanLook(bool can) => CanDo.Look = can;
    public void CanMove(bool can) => CanDo.Move = can;
    public void CanSprint(bool can) => CanDo.Sprint = can;
    public void CanJump(bool can) => CanDo.Jump = can;
    public void CanCrouch(bool can) => CanDo.Crouch = can;
    public void CanInteract(bool can) => CanDo.Interact = can;
}