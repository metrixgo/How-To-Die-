using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class HahaKiller : MonoBehaviour
{
    [SerializeField] private Transform player;

    private AudioSource ad;
    private Animator anim;
    private NavMeshAgent agent;

    private void Awake()
    {
        ad = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }

    public void StartChase()
    {
        StartCoroutine(StartC());
    }

    private IEnumerator StartC()
    {
        ad.Stop();
        anim.SetBool("Opened", true);
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).IsName("DrunkRun"));
        agent.SetDestination(player.position);
    }
}
