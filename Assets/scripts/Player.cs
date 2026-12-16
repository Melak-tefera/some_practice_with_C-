using System.Xml.Schema;
using UnityEngine;

public class Player : MonoBehaviour
{
    private float _jumptime;
    [SerializeField]private float _jumpvelocity=4;
    [SerializeField]private float _timeadd=0.4f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var horizontal = Input.GetAxis("Horizontal");
        Rigidbody2D rb= GetComponent<Rigidbody2D>();
        var vertical = rb.linearVelocity.y;
        if (Input.GetButtonDown("Fire1"))
        {
            _jumptime = Time.time + _timeadd;
        }
        if (Input.GetButton("Fire1") && _jumptime>Time.time)
        {
                    vertical = _jumpvelocity;
                }
        rb.linearVelocity = new Vector2(horizontal,vertical );
    }
}
