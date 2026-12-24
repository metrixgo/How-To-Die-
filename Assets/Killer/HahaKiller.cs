using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HahaKiller : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform playerCam;
    [SerializeField] private AudioSource musicPlayer;
    [SerializeField] private AudioSource effectsPlayer;
    [SerializeField] private AudioClip chase1;
    [SerializeField] private AudioClip chase2;
    [SerializeField] private AudioClip mus1;
    [SerializeField] private AudioClip mus2;
    [SerializeField] private GameObject obstacles;
    [SerializeField] private AudioClip fire;
    [SerializeField] private AudioClip blankShot;
    [SerializeField] private TextMeshProUGUI prompt;
    [SerializeField] private RawImage ri;
    [SerializeField] private Material mat;
    [SerializeField] private CinemachineBrain brain;
    [SerializeField] private GameObject jumpscareCam;
    [SerializeField] private GameObject head;
    [SerializeField] private AudioClip jumpscare;

    private AudioSource ad;
    private Animator anim;
    private NavMeshAgent agent;

    public bool gotGun = false;
    private bool chasing = false;
    private bool shot = false;
    private int bullets = 3;
    private bool dead = false;

    private void Awake()
    {
        ad = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (dead)
        {
            prompt.text = "";
            return;
        }

        if (chasing)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);

            if(Vector3.Distance(transform.position, player.position) < 1f)
            {
                dead = true;
                StartCoroutine(Die());
            }

            if (!shot && gotGun && Keyboard.current.rKey.wasPressedThisFrame)
            {
                if (bullets > 0)
                {
                    effectsPlayer.PlayOneShot(fire);
                    bullets--;
                    if (Physics.Raycast(playerCam.position, playerCam.forward, out RaycastHit hit) && hit.collider.name == "HahaKiller")
                        Shot();
                }
                else
                    effectsPlayer.PlayOneShot(blankShot);
            }
        }
        else
            agent.isStopped = true;

        if (chasing && !shot && gotGun && bullets > 0) prompt.text = "Press [R] to fire";
        else prompt.text = "";
    }

    public void StartChase()
    {
        StartCoroutine(StartC());
    }

    public void Shot()
    {
        StartCoroutine(ShotC());
    }

    private IEnumerator Die()
    {
        yield return new WaitUntil(() => player.gameObject.activeSelf);
        ad.Stop();
        musicPlayer.Stop();
        effectsPlayer.PlayOneShot(jumpscare);
        brain.DefaultBlend = new CinemachineBlendDefinition(
            CinemachineBlendDefinition.Styles.EaseInOut,
            0.1f
        );
        player.gameObject.SetActive(false);
        jumpscareCam.SetActive(true);
        yield return new WaitForSeconds(0.3f);
        StartCoroutine(GameManager.Instance.EnterCutScene(0f));
        yield return new WaitForSeconds(5f);
        brain.DefaultBlend = new CinemachineBlendDefinition(
            CinemachineBlendDefinition.Styles.EaseInOut,
            0f
        );
        jumpscareCam.SetActive(false);
        head.SetActive(true);
        yield return StartCoroutine(GameManager.Instance.ExitCutScene(5f));
        yield return StartCoroutine(GameManager.Instance.EnterCutScene(2f));
        SceneManager.LoadScene("TrainScene");
    }

    private IEnumerator StartC()
    {
        ad.Stop();
        musicPlayer.Stop();
        anim.SetBool("Opened", true);
        obstacles.SetActive(true);
        ri.material = mat;
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).IsName("DrunkRun"));
        chasing = true;
        ad.clip = chase1;
        ad.Play();
        musicPlayer.spatialBlend = 0f;
        musicPlayer.clip = mus1;
        musicPlayer.Play();
    }

    private IEnumerator ShotC()
    {
        ad.Stop();
        musicPlayer.Stop();
        shot = true;
        chasing = false;
        anim.SetBool("Shot", true);
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).IsName("InjuredRun"));
        chasing = true;
        ad.clip = chase2;
        ad.Play();
        musicPlayer.clip = mus2;
        musicPlayer.Play();
    }
}
