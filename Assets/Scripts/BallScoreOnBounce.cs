using UnityEngine;

public class BallScoreOnBounce : MonoBehaviour
{
    [SerializeField] private Game01Manager manager;
    
    void Awake()
    {
        if(manager == null) manager = FindObjectOfType<Game01Manager>();
    }
}
