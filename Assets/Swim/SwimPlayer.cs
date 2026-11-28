using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SwimPlayer : MonoBehaviour
{
    [SerializeField] private SwimScene ss;
    [SerializeField] private Transform playerCam;
    [SerializeField] private AudioSource underwater;
    [SerializeField] private AudioSource seaWave;
    [SerializeField] private Volume volume;
    [SerializeField] private RawImage oBar;
    [SerializeField] private Image screen;
    [SerializeField] private AudioSource heart;
    [SerializeField] private AudioSource creepy;
    [SerializeField] private AudioSource clothes;
    [SerializeField] private AudioSource underwater2;
    [SerializeField] private GameObject limit;
    [SerializeField] private GameObject dScreen;
    private RectTransform oBarPos;
    private Vignette v;

    private float speed = 700f;
    private float waterY = 0.15f;
    private float oxygen = 100f;
    private bool freezed = false;
    private bool drowned = false;

    private Color seaFog = new Color(0.243f, 0.349f, 0.412f);

    private GameInput input;
    private InputAction moveAction;

    private Rigidbody rb;
    private CinemachinePanTilt camPanTilt;
    private InputAxisControllerBase<CinemachineInputAxisController.Reader>.Controller camX;
    private InputAxisControllerBase<CinemachineInputAxisController.Reader>.Controller camY;
    private AudioLowPassFilter swimFilter;
    private AudioSource swim;
    private BoxCollider bc;

    private Vector3 move;

    private void Awake()
    {
        oBarPos = oBar.rectTransform;
        volume.profile.TryGet(out v);

        input = new GameInput();
        moveAction = input.Player.Move;

        rb = GetComponent<Rigidbody>();
        camPanTilt = GetComponent<CinemachinePanTilt>();
        CinemachineInputAxisController camController = GetComponent<CinemachineInputAxisController>();
        foreach (InputAxisControllerBase<CinemachineInputAxisController.Reader>.Controller controller in camController.Controllers)
        {
            if (controller.Name == "Look X (Pan)") camX = controller;
            else if (controller.Name == "Look Y (Tilt)") camY = controller;
            else Debug.LogError("Unknown Cinemachine Controller Name: " + controller.Name);
        }
        swimFilter = GetComponent<AudioLowPassFilter>();
        swim = GetComponent<AudioSource>();
        bc = GetComponent<BoxCollider>();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void Start()
    {
        rb.AddForce(Vector3.down * 10f);
        camPanTilt.TiltAxis.Value = playerCam.eulerAngles.x;
        camPanTilt.PanAxis.Value = playerCam.eulerAngles.y;
    }

    private void Update()
    {
        if (freezed)
        {
            camX.Input.Gain = 0;
            camY.Input.Gain = 0;
            rb.AddForce(Vector3.down * 0.1f);
            return;
        }

        float forward = moveAction.ReadValue<Vector2>().y;
        move = transform.forward * forward * speed * Time.deltaTime;
        if (transform.position.y > waterY) move.y = 0f;
        rb.AddForce(move);
        if(transform.position.y > waterY) rb.AddForce(Vector3.down * 0.6f);
        else rb.AddForce(Vector3.up * 0.3f);

        if (transform.position.y < waterY - 0.1f)
        {
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, seaFog, Time.deltaTime);
            RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, 0.05f, Time.deltaTime);
            if(oxygen > 10f) underwater.volume = Mathf.Lerp(underwater.volume, 0.4f, Time.deltaTime * 2f);
            seaWave.volume = Mathf.Lerp(seaWave.volume, 0.1f, Time.deltaTime * 2f);
            swimFilter.cutoffFrequency = 2000f;
            float m = limit.activeSelf ? 3f : 0.5f;
            if (oxygen > 10f) oxygen = Mathf.MoveTowards(oxygen, 0f, Time.deltaTime * m);
            else oxygen = Mathf.MoveTowards(oxygen, 0f, Time.deltaTime * m / 10f * oxygen);
        }
        else
        {
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, Color.gray, Time.deltaTime * 5f);
            RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, 0.01f, Time.deltaTime * 5f);
            underwater.volume = Mathf.Lerp(underwater.volume, 0f, Time.deltaTime * 5f);
            seaWave.volume = Mathf.Lerp(seaWave.volume, 0.7f, Time.deltaTime * 5f);
            swimFilter.cutoffFrequency = 5007.7f;
            oxygen = Mathf.MoveTowards(oxygen, 100f, Time.deltaTime * 20f);
        }

        float offset = Mathf.Lerp(0f, Screen.width / 2f, 1f - (oxygen - 0.5f) / 100f);
        oBarPos.offsetMin = new Vector2(offset, oBarPos.offsetMin.y);
        oBarPos.offsetMax = new Vector2(-offset, oBarPos.offsetMax.y);
        if (oxygen > 10f)
        {
            oBar.color = new Color(1f, 1f, 1f, Mathf.Lerp(0f, 0.1f, 1f - oxygen / 100f));
            speed = 700f;
            v.intensity.value = 0.5f;
            heart.volume = 0f;
            creepy.volume = 0.02f;
            screen.color = Color.clear;
            camX.Input.Gain = 15f;
            camY.Input.Gain = -15f;
        }
        else
        {
            oBar.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.1f, 1f, 1f - oxygen / 10f));
            speed = Mathf.Lerp(700f, 100f, 1f - oxygen / 10f);
            v.intensity.value = Mathf.Lerp(0.5f, 1f, 1f - oxygen / 10f);
            heart.volume = Mathf.Lerp(0f, 0.7f, 1f - oxygen / 10f);
            creepy.volume = Mathf.Lerp(0.02f, 0.25f, 1f - oxygen / 10f);
            underwater.volume = Mathf.Lerp(0.4f, 0.1f, 1f - oxygen / 10f);
            screen.color = Color.Lerp(Color.clear, Color.black * 0.8f, 1f - oxygen / 10f);
            camX.Input.Gain = Mathf.Lerp(15f, 5f, 1f - oxygen / 10f);
            camY.Input.Gain = -Mathf.Lerp(15f, 5f, 1f - oxygen / 10f);
        }

        if(oxygen < 0.5f && !drowned)
        {
            drowned = true;
            StartCoroutine(Drown());
            freezed = true;
        }

        if(forward > 0.1f) swim.volume = 1f;
        else swim.volume = 0.05f;
    }

    public IEnumerator Capture()
    {
        clothes.Play();
        limit.SetActive(true);
        limit.transform.parent = null;
        bc.size = Vector3.one * 0.1f;

        underwater2.Play();
        float t = 0f, l = 2f;
        while(t < l)
        {
            t += Time.deltaTime;
            underwater2.volume = Mathf.Lerp(0f, 0.8f, t / l);
            yield return null;
        }
        underwater2.volume = 0.8f;
        dScreen.SetActive(true);
        yield return StartCoroutine(ss.DisplayDialogue("You", "......"));
        yield return StartCoroutine(ss.DisplayDialogue("You", "My clothes are trapped..."));
        dScreen.SetActive(false);
        yield return new WaitForSeconds(5f);
        dScreen.SetActive(true);
        yield return StartCoroutine(ss.DisplayDialogue("You", "...sorry."));
        dScreen.SetActive(false);
    }

    private IEnumerator Drown()
    {
        yield return StartCoroutine(GameManager.Instance.EnterCutScene(5f));
        SceneManager.LoadScene("KillerScene");
    }
}