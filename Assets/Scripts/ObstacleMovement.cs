using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float speed = 0.8f;


    void Update()
    {
        if (Time.timeScale == 1f)
        {
            GetComponent<Transform>().Translate(-speed * Time.deltaTime, 0, 0);
        }
    }
}
