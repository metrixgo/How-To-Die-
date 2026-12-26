using UnityEngine;

public class StartTrainTrigger : MonoBehaviour
{
    [SerializeField] private TrainScene ts;

    private void OnTriggerEnter(Collider other)
    {
        ts.StartShow();
        Destroy(gameObject);
    }
}
