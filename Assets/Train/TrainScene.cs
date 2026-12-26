using System.Collections;
using UnityEngine;

public class TrainScene : MonoBehaviour
{
    [SerializeField] private AudioSource ad;
    [SerializeField] private AudioClip alert;
    [SerializeField] private Transform[] levers;
    private Quaternion end = Quaternion.identity;
    private Quaternion start = Quaternion.Euler(0f, 0f, -90f);

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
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
        yield return new WaitForSeconds(4f);

        float t = 0f, l = 5f;
        while (t < l)
        {
            foreach (Transform tr in levers)
                tr.localRotation = Quaternion.Slerp(start, end, t / l);

            t += Time.deltaTime;
            yield return null;
        }
    }
}
