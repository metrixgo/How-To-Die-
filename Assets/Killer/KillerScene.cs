using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class KillerScene : MonoBehaviour
{
    public AudioSource elevator;
    public Interactable door;
    private Vector3 midPos = new Vector3(30.1326771f, 17.6422615f, -6.61999989f);
    private Vector3 downPos = new Vector3(30.1326771f, 3.875f, -6.61999989f);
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
    [SerializeField] private AudioSource lockDoor;
    [SerializeField] private AudioSource lockElevator;
    [SerializeField] private GameObject normDoor; 
    [SerializeField] private GameObject revolver;
    [SerializeField] private AudioClip pickUp;
    [SerializeField] private AudioClip shot;
    [SerializeField] private AudioClip blankShot;
    [SerializeField] private HahaKiller killer;
    [SerializeField] private GameObject askKiller;

    private GameInput input;
    private InputAction skipAction;

    private bool haveGun = false;
    private bool trying = false;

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
        Destroy(lockDoor.gameObject);
        normDoor.SetActive(true);
    }

    public void PickUpRevolver()
    {
        haveGun = true;
        killer.gotGun = true;
        effectsPlayer.PlayOneShot(pickUp);
        Destroy(revolver);
    }

    public void TryDoor()
    {
        if (!trying)
        {
            trying = true;
            StartCoroutine(TryDoorC());
        }
    }

    public void TryElevator()
    {
        if (!trying)
        {
            trying = true;
            StartCoroutine(TryElevatorC());
        }
    }

    public void StartChase()
    {
        Destroy(askKiller);
        StartCoroutine(KillerStand());
    }

    private IEnumerator KillerStand()
    {
        focus.SetActive(false);
        player.CanDo.Move = false;
        dScreen.SetActive(true);
        yield return StartCoroutine(DisplayDialogue("You", "...Hello?"));
        yield return StartCoroutine(DisplayDialogue("", "..."));
        yield return StartCoroutine(DisplayDialogue("", "......"));
        yield return StartCoroutine(DisplayDialogue("You", "Hey, are you okay? This is midnight right now, and you can't be here."));
        yield return StartCoroutine(DisplayDialogue("", "..."));
        yield return StartCoroutine(DisplayDialogue("", "......"));
        yield return StartCoroutine(DisplayDialogue("You", "Are you listening to me??? I'm gonna call the-"));
        dScreen.SetActive(false);
        focus.SetActive(true);
        player.CanDo.Move = true;
        killer.StartChase();
    }

    private IEnumerator TryDoorC()
    {
        lockDoor.Play();
        yield return new WaitForSeconds(0.1f);
        focus.SetActive(false);
        player.CanDo.Move = false;
        dScreen.SetActive(true);
        yield return StartCoroutine(DisplayDialogue("You", "Door is locked... I need to get a key somewhere..."));
        if(!haveGun)
            yield return StartCoroutine(DisplayDialogue("You", "...And I better get a gun from the cabinet. I don't think going in there directly is a good idea..."));
        dScreen.SetActive(false);
        focus.SetActive(true);
        player.CanDo.Move = true;
        trying = false;
    }

    private IEnumerator TryElevatorC()
    {
        lockElevator.Play();
        yield return new WaitForSeconds(0.1f);
        focus.SetActive(false);
        player.CanDo.Move = false;
        dScreen.SetActive(true);
        yield return StartCoroutine(DisplayDialogue("You", "There's no electricity now..."));
        dScreen.SetActive(false);
        focus.SetActive(true);
        player.CanDo.Move = true;
        trying = false;
    }

    private IEnumerator DisplayDialogue(string speaker, string content)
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