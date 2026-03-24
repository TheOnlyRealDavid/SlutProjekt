using UnityEngine;

public class DropperSpawner : MonoBehaviour
{

    [SerializeField]
    GameObject DropperPrefab;

    Animator Color;
    playerController player;

    void Start()
    {
        Color = GetComponent<Animator>();    
        player = FindObjectOfType<playerController>();
        Color.Play("DropperSpawnerRed");
    }

    void Update()
    {   
        if (player == null) return;

        if (player.playerMoney >= dropperPrice)
        {
            Color.Play("DropperSpawner"); // kan köpa
        }
        else
        {
            Color.Play("DropperSpawnerRed"); // kan inte köpa
        }
    }

    static int dropperPrice = 100; // Static för att alla cloner ska dela på samma variabel

       void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerController player = collision.GetComponent<playerController>();

                if(player.playerMoney >= dropperPrice)
                {
                    Instantiate(DropperPrefab, transform.position + Vector3.up * 0.3f, Quaternion.identity); //spawnar droppern på lite över SpawnerSpritens plats

                    player.playerMoney -= dropperPrice;

                    dropperPrice *= 2; //Nästa dropper kommer att ha ökat priset med 100%

                    Destroy(this.gameObject); // förstör spawnerSpriten efter att ha spawnat droppern
                    
                }
                
        }
    }
    public static int GetPrice() //En metod där jag hämtar dropperPriset som jag sedan anropar i DropperPriceText scriptet för att se hur myclet det kostar
    {
        return dropperPrice;
    }
}
