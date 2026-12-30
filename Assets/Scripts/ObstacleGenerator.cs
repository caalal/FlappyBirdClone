using UnityEngine;

public class ObstacleGenerator : MonoBehaviour
{
    public float timeMax = 1f;
    private float timeInit = 0;
    public GameObject obstacle;
    public GameObject obstacleOrigin;
    public float high = 3f;

    void Start()
    {
        
    }
 
    void Update()
    {
        if(timeInit > timeMax)
        {  
            Debug.Log("Obstacle generated");
            GameObject obstacleNew = Instantiate(obstacle);
            obstacleNew.transform.position = obstacleOrigin.transform.position + new Vector3(0, Random.Range(-high, high), 0);
            Destroy(obstacleNew, 6);
            timeInit = 0;
        }
        else
        {
            timeInit += Time.deltaTime;
        }
    }

}
