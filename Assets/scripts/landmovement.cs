using System.Timers;
using UnityEngine;

public class landmovement : MonoBehaviour
{
    public int speed = 4;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += (Vector3.left * speed) * Time.deltaTime;
    }
}
