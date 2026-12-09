using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

    public GameObject player;
    private PlayerMovement movement;

    public Vector3[] checkPoints;
    public int level = 0;

    private bool coinsChecked = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movement = player.GetComponent<PlayerMovement>();
        movement.initialPos = checkPoints[0];
    }

    // Update is called once per frame
    void Update()
    {
        //Coin logic
        if (movement.respawning == false) coinsChecked = false;
        if (movement.respawning == true && coinsChecked == false)
        {
            resetCoins(level);
        }


        //Updating Checkpoints
        if (movement.respawning == false)
        {
            if (player.transform.position.x >= checkPoints[level+1].x) //Just make sure to always have 1 extra checkpoint that's at an unobtainable x value
            {
                level++;
                movement.initialPos = checkPoints[level];
            }
        }

    }

    private void resetCoins(int level)
    {
        GameObject levelCoins = transform.GetChild(level).gameObject;
        
        for (int i = 0; i < levelCoins.transform.childCount; i++)
        {
            GameObject coin = levelCoins.transform.GetChild(i).gameObject;

            //Show the coin
            SpriteRenderer sprite = coin.GetComponent<SpriteRenderer>();
            sprite.enabled = true;

            //Re-enable the coin's hitbox
            BoxCollider2D collider = coin.GetComponent<BoxCollider2D>();
            collider.enabled = true;
            
        }

        coinsChecked = true;
    }
}
