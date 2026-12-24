using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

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

    private AudioSource ad;
    private Animator anim;
    private NavMeshAgent agent;

    public bool gotGun = false;
    private bool chasing = false;
    private bool shot = false;
    private int bullets = 3;

    private void Awake()
    {
        ad = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (chasing)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);

            if (!shot && gotGun && bullets > 0 && Keyboard.current.rKey.wasPressedThisFrame)
            {
                effectsPlayer.PlayOneShot(fire);
                bullets--;
                if (Physics.Raycast(playerCam.position, playerCam.forward, out RaycastHit hit) && hit.collider.name == "HahaKiller")
                    Shot();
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

    private IEnumerator StartC()
    {
        ad.Stop();
        musicPlayer.Stop();
        anim.SetBool("Opened", true);
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).IsName("DrunkRun"));
        obstacles.SetActive(true);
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
