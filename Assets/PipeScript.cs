using UnityEngine;

public class PipeScript : MonoBehaviour
{

    public float deadZone = -15f;
    private bool hasScored = false;

    void Update()
    {
        if (GameManager.instance != null)
        {
            transform.position += Vector3.left * GameManager.instance.pipeSpeed * Time.deltaTime;
        }

        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}
