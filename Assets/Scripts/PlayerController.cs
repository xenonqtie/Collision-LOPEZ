using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;
    public float gravity = -20f;
    
    private Vector3 velocity;
    private bool isGrounded;

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal"); 
        float moveZ = Input.GetAxis("Vertical");  
        velocity.x = moveX * speed;
        velocity.z = moveZ * speed;

        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = jumpForce;
            isGrounded = false;
        }

        velocity.y += gravity * Time.deltaTime;
        transform.position += velocity * Time.deltaTime; 
        isGrounded = false;
    }

    public void ResolveCollision(AABB_Box other)
    {
        switch (other.type)
        {
            case BoxType.Ground:
                if (velocity.y < 0) 
                {
                    transform.position = new Vector3(transform.position.x, other.Bounds.max.y + 0.5f, transform.position.z);
                    velocity.y = 0;
                    isGrounded = true;
                }
                break;
            case BoxType.Obstacle:
                transform.position -= velocity * Time.deltaTime;
                velocity.x = 0;
                velocity.z = 0;
                break;
            case BoxType.FallCollider:
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                break;
        }
    }
}