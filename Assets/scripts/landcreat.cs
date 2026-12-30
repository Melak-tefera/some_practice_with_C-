using System.Threading;
using UnityEngine;

public class landcreat : MonoBehaviour
{
    public GameObject land;
    public float timer = 0;
    public float gaprate = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Spawn();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= gaprate)
        {
            Spawn();
            timer = 0;
        }
        
    }
    void Spawn()
    {
        Instantiate(land, transform.position, Quaternion.identity);
    }
}
