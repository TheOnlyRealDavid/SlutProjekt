using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerController : MonoBehaviour
{
    
    Vector2 movement = Vector2.zero; // sparar gubbens röreslemängd
    [SerializeField]
    float speed = 5; //hur snabby gubben springer

    [SerializeField]
    float jumpForce = 10; //Hur kraftigt gubben hoppar

    Rigidbody2D rb;
    bool isGrounded; // kommer senare kolla om gubben är på marken
    Animator anim;

    [SerializeField]
    public int playerMoney;

    void Start()
    {
        anim = GetComponent<Animator>();
        anim.Play("Idle");
        rb = GetComponent<Rigidbody2D>(); // här hämtar den rigidbody i gubben och rb referarade vi tidigare till rigidbody
    }

    void FixedUpdate()
    {
        // Flyttar gubben i X-led men låter Y styras av fysik
        rb.linearVelocity = new Vector2(movement.x, rb.linearVelocity.y); 
    }

    void OnMove(InputValue value)
    {
        Vector2 vector = value.Get<Vector2>();
        movement = vector * speed;

        if(movement.magnitude == 0) // när jag står stilla så spelas animationen Idle
        {
            anim.Play("Idle");
        }
        else if (movement.x < 0) //när jag rör mig åt vänster så spelas animationen WalkLeft
        {
            anim.Play("WalkLeft");
        }

        else if (movement.x > 0) //när jag rör mig åt höger spelas animationen WalkRight
        {
            anim.Play("WalkRight");
        }
    }

    void OnJump(InputValue value)
    {
        if (isGrounded) // Hoppar bara om spelaren är på marken
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); // Ger spelaren uppåt-kraft
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)   // Om vi träffar något underifrån (normal pekar uppåt)
            {
                isGrounded = true; // Jag är på marken säts som true och jag kan hoppa igen
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    void OnTriggerEnter2D(Collider2D collision) // kollitionen med Moneygenerator spriten ger mig player money
    {
        if(collision.CompareTag("MoneyGenerator")) // nu har jag förmodligen gjort så att när jag bara collidar med  MoneyGenerator så körs koden och inte när jag kollidar med vas som helst som det tidigare var
        {
            moneyGenerator generator = collision.GetComponent<moneyGenerator>();
            playerMoney += generator.money;
            generator.money = 0;
            
        }
    }


}
