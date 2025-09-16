using UnityEngine;

public class WASD_RB : MonoBehaviour
{
    //Variables 
    public Rigidbody2D rb;
    public float forceamount = 2.5f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Attach the Rigidbody from this object to the first script as rb
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //Make the square move up when i press W
        if (Input.GetKey(KeyCode.W))
        { rb.AddForce(Vector2.up * forceamount); }

        //Make the square move down when I press S
        if (Input.GetKey(KeyCode.S))
        { rb.AddForce(Vector2.down * forceamount); }

        //Make the square move left when pressed A
        if (Input.GetKey(KeyCode.A))
        { rb.AddForce(Vector2.left * forceamount); }

        //Make the square move right when I press D
        if (Input.GetKey(KeyCode.D))
        {
            rb.AddForce(Vector2.right * forceamount);
        }
    }
} 