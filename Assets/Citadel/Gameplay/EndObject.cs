using UnityEngine;

public sealed class EndObject : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) MazeRound.Active.ReachExit();
    }
}
