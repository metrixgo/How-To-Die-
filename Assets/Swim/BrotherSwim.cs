using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

public class BrotherSwim : MonoBehaviour
{
    [SerializeField] private SwimScene ss;
    [SerializeField] private GameObject focus;
    [SerializeField] private GameObject dScreen;
    [SerializeField] private PlayerController player;
    [SerializeField] private AudioSource writingEffectsPlayer;
    [SerializeField] private GameObject removeThis;

    private bool gotGoggles = true;

    private Animator anim;
    private SplineAnimate sa;
    private AudioSource ad;

    private bool asking = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        sa = GetComponent<SplineAnimate>();
        ad = GetComponent<AudioSource>();
    }

    public void Ask()
    {
        if(!asking) StartCoroutine(Check());
    }

    public void GetGoggles()
    {
        gotGoggles = true;
    }

    private IEnumerator Check()
    {
        asking = true;
        dScreen.SetActive(true);
        focus.SetActive(false);
        player.CanDo.Move = false;
        if (!gotGoggles)
        {
            yield return StartCoroutine(ss.DisplayDialogue("Brother", "Go get your goggles upstairs!!! It's very dangerous to swim without it!!!"));
            yield return StartCoroutine(ss.DisplayDialogue("You", "Alright..."));
            asking = false;
        }
        else
        {
            yield return StartCoroutine(ss.DisplayDialogue("Brother", "Looks like you're ready!"));
            yield return StartCoroutine(ss.DisplayDialogue("Brother", "Follow me closely. I don't want you to get lost... hehe."));
            yield return StartCoroutine(ss.DisplayDialogue("You", "Sure..."));
        }
        dScreen.SetActive(false);
        focus.SetActive(true);
        player.CanDo.Move = true;

        if (gotGoggles)
        {
            focus.SetActive(false);
            anim.SetInteger("State", 1);
            float t = 0f, l = 3f, start = 0f, end = sa.Container.Spline.ConvertIndexUnit(5, PathIndexUnit.Knot, PathIndexUnit.Normalized);
            while (t < l)
            {
                t += Time.deltaTime;
                sa.NormalizedTime = Mathf.Lerp(start, end, t / l);
                yield return null;
            }

            anim.SetInteger("State", 2);
            yield return new WaitForSeconds(1.4f);

            t = 0f; l = 1f; start = end; end = sa.Container.Spline.ConvertIndexUnit(7, PathIndexUnit.Knot, PathIndexUnit.Normalized);
            bool played = false;
            while (t < l)
            {
                if (t > 0.6f && !played)
                {
                    Destroy(removeThis);
                    played = true;
                    ad.Play();
                }
                t += Time.deltaTime;
                sa.NormalizedTime = Mathf.Lerp(start, end, t / l);
                yield return null;
            }

            t = 0f; l = 3f; start = end; end = sa.Container.Spline.ConvertIndexUnit(8, PathIndexUnit.Knot, PathIndexUnit.Normalized);
            while (t < l)
            {
                t += Time.deltaTime;
                sa.NormalizedTime = Mathf.Lerp(start, end, t / l);
                yield return null;
            }

            t = 0f; l = 150f; start = end; end = 1f;
            while (t < l)
            {
                t += Time.deltaTime;
                sa.NormalizedTime = Mathf.Lerp(start, end, t / l);
                yield return null;
            }
        }
    }
}