using UnityEngine;

public class FallingItem : MonoBehaviour
{
    public float fallSpeed = 3f;
    public float groundY = -4f;

    void Update()
    {
        // Move down every frame
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        // The flag reached the ground: the player missed it
        if (transform.position.y < groundY)
        {
            GameManager.instance.GameOver();
            Destroy(gameObject);
        }
    }
}
