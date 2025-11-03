using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public GameObject ballPrefab;
    private GameObject currentBall;

    void Start() => SpawnBall();

    public void SpawnBall()
    {
        if(currentBall != null) Destroy(currentBall);
        currentBall = Instantiate(ballPrefab, new Vector3(0, 3, 0), Quaternion.identity);
    }
}
