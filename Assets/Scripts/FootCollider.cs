using UnityEngine;

public class FootCollider : MonoBehaviour
{
    public float jumpForce = 10f;
    private Rigidbody2D player;
    private AudioSource jumpAudio;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponentInParent<Rigidbody2D>();
        jumpAudio = GetComponentInParent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && player.linearVelocity.y < 0)
        {
            player.linearVelocity = new Vector2(player.linearVelocity.x, jumpForce);
            jumpAudio.Play();
            if (collision.GetComponent<PatrollingEnemy>())
            {
                collision.GetComponent<PatrollingEnemy>().GetHit();
            }
        }
    }
}
