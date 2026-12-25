using System.Collections;
using UnityEngine;

public class TrainScene : MonoBehaviour
{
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
}
