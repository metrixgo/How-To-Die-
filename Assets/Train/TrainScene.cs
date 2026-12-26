using System.Collections;
using UnityEngine;

public class TrainScene : MonoBehaviour
{
    [SerializeField] private AudioSource ad;
    [SerializeField] private AudioClip alert;
    [SerializeField] private Transform[] levers;
    [SerializeField] private MeshRenderer[] signals;
    [SerializeField] private Material sigMat;
    [SerializeField] private GameObject train; 
    private Quaternion leverStart = Quaternion.Euler(0f, 0f, -85f);
    private Quaternion leverEnd = Quaternion.identity;
    private Vector3 trainStart = new Vector3(-1000f, -5.31500006f, 4.33599854f);
    private Vector3 trainEnd = new Vector3(1000f, -5.31500006f, 4.33599854f);

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        sigMat = new Material(sigMat);
        foreach(MeshRenderer sig in signals)
            sig.material = sigMat;
    }

    private IEnumerator Start()
    {
        /*
        yield return new WaitForSeconds(4f);
        yield return StartCoroutine(GameManager.Instance.DisplayDialogue("Someone dies."));
        yield return new WaitForSeconds(5f);
        yield return StartCoroutine(GameManager.Instance.DisplayDialogue("Because they chose to."));
        yield return new WaitForSeconds(3f);
        */
        yield return StartCoroutine(GameManager.Instance.ExitCutScene(1f));
    }

    public void StartShow()
    {
        StartCoroutine(EnterTrain());
    }

    private IEnumerator EnterTrain()
    {
        ad.clip = alert;
        ad.Play();
        StartCoroutine(BlinkSig());
        yield return new WaitForSeconds(4f);

        float t = 0f, l = 5f;
        while (t < l)
        {
            foreach (Transform tr in levers)
                tr.localRotation = Quaternion.Slerp(leverStart, leverEnd, t / l);

            t += Time.deltaTime;
            yield return null;
        }

        foreach (Transform tr in levers)
            tr.localRotation = leverEnd;

        yield return new WaitForSeconds(3f);

        train.SetActive(true);
        t = 0f; l = 45f;
        while (t < l)
        {
            train.transform.localPosition = Vector3.Lerp(trainStart, trainEnd, t / l);
            t += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator BlinkSig()
    {
        float t = 0f, l = 0.1f, tL = 0.6f;
        while (t < l)
        {
            sigMat.SetFloat("_LS", t / l);
            t += Time.deltaTime;
            yield return null;
        }
        sigMat.SetFloat("_LS", 1f);
        sigMat.SetFloat("_RS", 0f);
        yield return new WaitForSeconds(tL - l);
        while (true)
        {
            t = 0f;
            while (t < l)
            {
                sigMat.SetFloat("_LS", 1f - t / l);
                sigMat.SetFloat("_RS", t / l);
                t += Time.deltaTime;
                yield return null;
            }
            sigMat.SetFloat("_LS", 0f);
            sigMat.SetFloat("_RS", 1f);
            yield return new WaitForSeconds(tL - l);
            t = 0f;
            while (t < l)
            {
                sigMat.SetFloat("_RS", 1f - t / l);
                sigMat.SetFloat("_LS", t / l);
                t += Time.deltaTime;
                yield return null;
            }
            sigMat.SetFloat("_LS", 1f);
            sigMat.SetFloat("_RS", 0f);
            yield return new WaitForSeconds(tL - l);
        }
    }
}
