using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class KillerScene : MonoBehaviour
{
    public AudioSource elevator;
    public Interactable door;
    private Vector3 midPos = new Vector3(30.1326771f, 17.6422615f, -6.64899731f);
    private Vector3 downPos = new Vector3(30.1326771f, 3.875f, -6.64899731f);
    private Vector3 upPos;

    [Header("Dialogue")]
    [SerializeField] private GameObject focus;
    [SerializeField] private GameObject dScreen;
    [SerializeField] private TextMeshProUGUI dContent;
    [SerializeField] private TextMeshProUGUI dSpeaker;
    [SerializeField] private AudioSource effectsPlayer;
    [SerializeField] private PlayerController player;
    [SerializeField] private AudioClip radio;

    [Header("Games")]
    [SerializeField] private GameObject key;
    [SerializeField] private AudioClip pickUpKey;
    [SerializeField] private GameObject revolver;
    [SerializeField] private AudioClip pickUp;
    [SerializeField] private AudioClip shot;
    [SerializeField] private Animator killer;

    private GameInput input;
    private InputAction skipAction;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        input = new GameInput();
        skipAction = input.Game.Skip;
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(GameManager.Instance.DisplayDialogue("Someone dies..."));
        yield return StartCoroutine(GameManager.Instance.DisplayDialogue("...because other people want them to..."));
        StartCoroutine(GameManager.Instance.ExitCutScene(1f));

        float t = 0f, l = 8f;
        while (t < l)
        {
            elevator.transform.position = Vector3.Lerp(midPos, downPos, t / l);
            t += Time.deltaTime;
            yield return null;
        }
        elevator.transform.position = downPos;
        elevator.Stop();
        door.enabled = true;

        yield return new WaitForSeconds(1f);
        focus.SetActive(false);
        player.CanDo.Move = false;
        dScreen.SetActive(true);
        effectsPlayer.PlayOneShot(radio);
        yield return StartCoroutine(DisplayDialogue("Audio", "Worker 0419, do you copy."));
        effectsPlayer.PlayOneShot(radio);
        yield return StartCoroutine(DisplayDialogue("You", "Yes. Please continue."));
        effectsPlayer.PlayOneShot(radio);
        yield return StartCoroutine(DisplayDialogue("Audio", "I know it's really hard to do such things during midnight... But I'm glad you volunteered!"));
        effectsPlayer.PlayOneShot(radio);
        yield return StartCoroutine(DisplayDialogue("Audio", "It's just that there were some... uh... strange noises going down there."));
        effectsPlayer.PlayOneShot(radio);
        yield return StartCoroutine(DisplayDialogue("Audio", "We suspect there is someone trespassing the property. So I want you to go check out and make sure they leave."));
        effectsPlayer.PlayOneShot(radio);
        yield return StartCoroutine(DisplayDialogue("You", "Yes. I understand."));
        effectsPlayer.PlayOneShot(radio);
        yield return StartCoroutine(DisplayDialogue("Audio", "Great. I know people are getting more and more dangerous these years, so uh, if you're worried, go get yourself a gun from the cabinet."));
        effectsPlayer.PlayOneShot(radio);
        yield return StartCoroutine(DisplayDialogue("You", "Yes. I copy."));
        effectsPlayer.PlayOneShot(radio);
        yield return StartCoroutine(DisplayDialogue("Audio", "Thanks. ---DISCONNECTED---"));
        dScreen.SetActive(false);
        focus.SetActive(true);
        player.CanDo.Move = true;
    }

    public void PickUpKey()
    {
        effectsPlayer.PlayOneShot(pickUpKey);
        Destroy(key);
    }

    public void PickUpRevolver()
    {
        effectsPlayer.PlayOneShot(pickUp);
        Destroy(revolver);
    }

    public IEnumerator DisplayDialogue(string speaker, string content)
    {
        dSpeaker.text = speaker;
        dContent.text = "";
        yield return new WaitForSeconds(0.05f);
        effectsPlayer.Play();

        float t = 0f, gap = 0.05f;
        int idx = 0;
        while (idx < content.Length)
        {
            t += Time.deltaTime;
            if (t >= gap)
            {
                t -= gap;
                dContent.text += content[idx++];
            }
            if (skipAction.WasPressedThisFrame())
            {
                dContent.text = content;
                break;
            }
            yield return null;
        }

        effectsPlayer.Stop();
        dContent.text = content;

        yield return new WaitForSeconds(0.05f);
        yield return new WaitUntil(() => skipAction.WasPressedThisFrame());
    }
}