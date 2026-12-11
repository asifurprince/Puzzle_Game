using UnityEngine;

public abstract class MazeHazard : MonoBehaviour
{
    public string hazardName;
    public Collider Hitbox => GetComponent<Collider>();
    protected bool Running => MazeRound.Active && MazeRound.Active.IsPlaying;

    protected void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && Running) MazeRound.Active.Fail(hazardName);
    }

    protected void OnTriggerStay(Collider other) => OnTriggerEnter(other);
}
