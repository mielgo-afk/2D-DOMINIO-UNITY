using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField]
    private Transform currentCheckpoint;

    public Transform actualcheckpoint
    {
        get
        {
            return currentCheckpoint;
        }
    }

    private void Start()
    {
        FindAnyObjectByType<PlayerController>().transform.position = currentCheckpoint.position;
    }

    public void MoveGameObjectToCurrentPoint (GameObject objectToMove)
    {
        objectToMove.transform.position = currentCheckpoint.position;
    }
}
