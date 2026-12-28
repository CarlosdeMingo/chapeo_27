// Descripción: rebote mínimo en las paredes: si la pelota las toca, sale con velocidad suficiente para no quedarse pegada.

using UnityEngine;

/// <summary>
/// Va en el objeto Walls, padre de las paredes del campo. El motor de física ignora el rebote de los choques
/// muy lentos, así que la pelota se quedaba pegada a la pared, sin sitio para golpearla por detrás.
/// Este componente asegura una velocidad mínima de salida, solo cuando la pelota toca la pared.
/// Las porterías no son hijas de Walls, así que no empujan la pelota hacia fuera.
/// </summary>
public class WallBumper : MonoBehaviour
{
    [SerializeField] private Ball ball;
    [Tooltip("Distancia que se aleja como mínimo la pelota al tocar una pared. Una chapa mide 0.8.")]
    [SerializeField] private float bounceDistance = 1.5f;

    private Collider2D[] walls;
    private Collider2D ballCollider;

    private void Awake()
    {
        walls = GetComponentsInChildren<Collider2D>();
        ballCollider = ball.GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        // In a corner it touches two walls, so it leaves diagonally
        foreach (Collider2D wall in walls)
        {
            if (ballCollider.IsTouching(wall)) EnsureBounce(wall);
        }
    }

    private void EnsureBounce(Collider2D wall)
    {
        Rigidbody2D body = ball.Body;
        Vector2 direction = (body.position - wall.ClosestPoint(body.position)).normalized;

        // With linear damping, a speed of "distance * damping" stops exactly after that distance
        float minSpeed = bounceDistance * body.linearDamping;
        float currentSpeed = Vector2.Dot(body.linearVelocity, direction);

        // Strong hits already bounce faster than this, so they do not change
        if (currentSpeed < minSpeed)
        {
            body.linearVelocity += direction * (minSpeed - currentSpeed); // keeps the speed along the wall
        }
    }
}
