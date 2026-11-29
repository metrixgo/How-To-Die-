using System.Collections;
using UnityEngine;

public class KillerScene : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(GameManager.Instance.DisplayDialogue("That's it for now!"));
    }
}