using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tomatoController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    private Rigidbody2D rb;
    private bool isGrounded;
    AudioSource firstSound;
    AudioSource secondSound;
    AudioSource thirdSound;

    GameObject blender;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        firstSound = gameObject.AddComponent<AudioSource>();
        secondSound = gameObject.AddComponent<AudioSource>();
        thirdSound = gameObject.AddComponent<AudioSource>();

        firstSound.clip = Resources.Load<AudioClip>("jumpsound");
        secondSound.clip = Resources.Load<AudioClip>("potsound");
        thirdSound.clip = Resources.Load<AudioClip>("blendersound");

        this.blender = GameObject.Find("blender");
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            firstSound.Play();
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            transform.Translate(-1, 0, 0);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            transform.Translate(1, 0, 0);
        }

    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("heart"))
        {
            Destroy(collision.gameObject);
            GameObject director = GameObject.Find("GameDirector");
            director.GetComponent<GameDirector>().AddHeart();
        }
        else if (collision.gameObject.CompareTag("pot"))
        {
            secondSound.Play();
            

            StartCoroutine(DestroyAfterSound());
        }
        else if (collision.gameObject.CompareTag("blender"))
        {
            thirdSound.Play();
            StartCoroutine(DestroyAfterSound2());

        }
    }

    private IEnumerator DestroyAfterSound()
    {
        yield return new WaitForSeconds(secondSound.clip.length);
        Destroy(gameObject);
        GameObject director = GameObject.Find("GameDirector");
        director.GetComponent<GameDirector>().SetisGameOver();
    }

    private IEnumerator DestroyAfterSound2()
    {
        yield return new WaitForSeconds(secondSound.clip.length);
        Destroy(blender);
        GameObject director = GameObject.Find("GameDirector");
        director.GetComponent<GameDirector>().Decrease2Hp();
    }
}
