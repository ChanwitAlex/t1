using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class BirdScript1 : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flyStep = 10;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true || Input.GetMouseButtonDown(0) == true)
        {
            myRigidbody.linearVelocity = Vector2.up * flyStep;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("pipe"))
        {
            GameManager.instance.GameOver();
        }
        else if (collision.gameObject.CompareTag("score"))
        {
            GameManager.instance.IncreaseScore();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameManager.instance.GameOver();
        }
    }
}
