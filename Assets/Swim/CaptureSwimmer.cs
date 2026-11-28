using UnityEngine;

public class CaptureSwimmer : MonoBehaviour
{
    [SerializeField] private SwimPlayer sp;

    private void OnTriggerEnter(Collider other)
    {
        sp.StartCoroutine(sp.Capture());
        Destroy(gameObject);
    }
}
