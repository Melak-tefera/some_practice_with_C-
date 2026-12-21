using System.Xml.Schema;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class Player : MonoBehaviour
{
    public coinmanager cm;
    private float move;
    public Rigidbody2D rb;
    public float speed;
    public float jump;
    public bool isjumping;
    private bool canDoubleJump;
    //[SerializeField]private float _speed=4;
    //[SerializeField]private float _timeadd=0.4f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        move = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(speed*move, rb.linearVelocity.y);
        
        if (Input.GetButtonDown("Jump")&& isjumping==false)
                {
            rb.AddForce(new Vector2(rb.linearVelocity.x, jump));
            canDoubleJump = true;
        }
        else if (Input.GetButtonDown("Jump") && isjumping == true && canDoubleJump)  
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);   //  reset fall speed
            rb.AddForce(new Vector2(rb.linearVelocity.x, jump));       
            canDoubleJump = false;  
        }

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("coin"))
                {
            Destroy(other.gameObject);
            cm.count++;  
                }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("floar" ))
                {
            isjumping = false;
                }
    }
    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("floar"))
                {
                    isjumping=true;
                }
    }


}
