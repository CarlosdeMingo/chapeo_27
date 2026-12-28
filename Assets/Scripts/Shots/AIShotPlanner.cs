// Descripción: cerebro de la IA: decide con qué chapa disparar, hacia dónde y con cuánta fuerza.

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Calcula el mejor disparo para un equipo (clase C# pura, sin tiempos ni animaciones). Prueba cada chapa
/// contra varios puntos de la portería rival, puntúa cada opción y se queda con la mejor.
/// Si ninguna chapa puede empujar la pelota hacia delante, coloca una entre la pelota y su portería.
/// </summary>
public class AIShotPlanner
{
    private const float Bounciness = 0.8f;       // of the Bouncy physics material
    private const float ArrivalSpeed = 9f;       // speed the ball should still have when it reaches the goal
    private const float MinAlignment = 0.15f;    // below this the hit is too thin to control the ball
    private const float BlockedPenalty = 0.5f;   // something is between the ball and the goal
    private const float DistancePenalty = 0.02f; // per unit: long shots are less precise
    private const float GoalLineOffset = 0.75f;  // aim a bit in front of the goal trigger
    private const float DefenceDistance = 1.5f;  // how far behind the ball a defender is placed

    // Points of the goal to aim at, from its centre (the mouth is 3 units wide)
    private static readonly float[] GoalOffsets = { 0f, 0.8f, -0.8f };

    private readonly GameManager gm;
    private readonly float maxForce;

    /// <summary>
    /// Crea el planificador.
    /// </summary>
    /// <param name="gm">Contexto de la partida: pelota, porterías y equipos.</param>
    /// <param name="maxForce">Impulso máximo, el mismo que tiene el jugador humano.</param>
    public AIShotPlanner(GameManager gm, float maxForce)
    {
        this.gm = gm;
        this.maxForce = maxForce;
    }

    /// <summary>
    /// Elige el disparo de un equipo según cómo está el campo ahora mismo.
    /// </summary>
    /// <param name="team">Chapas que puede disparar.</param>
    /// <returns>Mejor disparo encontrado.</returns>
    public ShotCommand PlanShot(List<Chapa> team)
    {
        ShotCommand bestShot = null;
        float bestScore = float.NegativeInfinity;

        foreach (Chapa chapa in team)
        {
            foreach (float offset in GoalOffsets)
            {
                Vector2 target = GetGoalPoint(chapa.Side, offset);
                if (TryPlanAttack(chapa, target, out ShotCommand shot, out float score) && score > bestScore)
                {
                    bestShot = shot;
                    bestScore = score;
                }
            }
        }
        return bestShot != null ? bestShot : PlanDefence(team);
    }

    /// <summary>
    /// To send the ball towards the target, the chapa must hit it on the opposite side. When they touch,
    /// the centre of the chapa is at the "contact point": that is where it has to aim.
    /// </summary>
    private bool TryPlanAttack(Chapa chapa, Vector2 target, out ShotCommand shot, out float score)
    {
        shot = null;
        score = 0f;

        Rigidbody2D ball = gm.Spawner.Ball.Body;
        Vector2 ballPosition = ball.position;
        Vector2 chapaPosition = chapa.Body.position;
        float ballRadius = GetRadius(ball);
        float chapaRadius = GetRadius(chapa.Body);

        Vector2 ballDirection = (target - ballPosition).normalized;
        Vector2 contactPoint = ballPosition - ballDirection * (ballRadius + chapaRadius);
        Vector2 toContact = contactPoint - chapaPosition;
        Vector2 shotDirection = toContact.normalized;

        // 1 = chapa, ball and goal in a straight line; 0 or less = it cannot push the ball that way
        float alignment = Vector2.Dot(shotDirection, ballDirection);
        if (alignment < MinAlignment) return false;
        if (!IsPathClear(chapaPosition, contactPoint, chapaRadius, chapa.Body, ball)) return false;

        // Work backwards: speed the ball needs -> speed of the chapa at the hit -> speed at launch.
        // With linear damping, a body loses "damping" units of speed per unit of distance.
        float ballSpeed = ArrivalSpeed + ball.linearDamping * Vector2.Distance(ballPosition, target);
        float transfer = (1f + Bounciness) * chapa.Body.mass / (chapa.Body.mass + ball.mass) * alignment;
        float launchSpeed = ballSpeed / transfer + chapa.Body.linearDamping * toContact.magnitude;

        shot = CreateShot(chapa, shotDirection, launchSpeed);
        score = alignment - DistancePenalty * toContact.magnitude;
        if (!IsPathClear(ballPosition, target, ballRadius, ball, chapa.Body)) score -= BlockedPenalty;
        return true;
    }

    /// <summary>Puts the closest free chapa between the ball and its own goal, ready for the next turn.</summary>
    private ShotCommand PlanDefence(List<Chapa> team)
    {
        Vector2 ballPosition = gm.Spawner.Ball.Body.position;
        Vector2 ownGoal = GetGoalPoint(team[0].Side.Opposite(), 0f); // the goal the rival attacks
        Vector2 position = ballPosition + (ownGoal - ballPosition).normalized * DefenceDistance;

        Chapa best = null;
        float bestDistance = float.PositiveInfinity;
        foreach (Chapa chapa in team)
        {
            float distance = Vector2.Distance(chapa.Body.position, position);
            // A blocked chapa is only used if there is nothing better
            if (!IsPathClear(chapa.Body.position, position, GetRadius(chapa.Body), chapa.Body, null)) distance += 100f;

            if (distance < bestDistance)
            {
                best = chapa;
                bestDistance = distance;
            }
        }

        Vector2 path = position - best.Body.position;
        return CreateShot(best, path.normalized, best.Body.linearDamping * path.magnitude); // stops right there
    }

    /// <summary>Turns a launch speed into an impulse, discounting the multipliers that are applied later.</summary>
    private ShotCommand CreateShot(Chapa chapa, Vector2 direction, float launchSpeed)
    {
        float multiplier = chapa.PowerMultiplier * gm.Data.GetPowerMultiplier(chapa.Side);
        float force = Mathf.Min(launchSpeed * chapa.Body.mass / multiplier, maxForce);
        return new ShotCommand(chapa, direction * force);
    }

    /// <summary>Point of the goal that a team attacks, slightly inside the pitch.</summary>
    private Vector2 GetGoalPoint(TeamSide attacker, float offsetY)
    {
        Goal goal = attacker == TeamSide.Home ? gm.AwayGoal : gm.HomeGoal;
        Vector2 center = goal.transform.position;
        return new Vector2(center.x - Mathf.Sign(center.x) * GoalLineOffset, center.y + offsetY);
    }

    /// <summary>Moves a circle along the path and checks that it only touches the two ignored bodies.</summary>
    private static bool IsPathClear(Vector2 from, Vector2 to, float radius, Rigidbody2D ignoredA, Rigidbody2D ignoredB)
    {
        Vector2 path = to - from;
        // A bit smaller than the real size, so that brushing past something does not count
        RaycastHit2D[] hits = Physics2D.CircleCastAll(from, radius * 0.9f, path.normalized, path.magnitude);
        foreach (RaycastHit2D hit in hits)
        {
            Rigidbody2D body = hit.rigidbody;
            if (body == null || (body != ignoredA && body != ignoredB)) return false; // no body = wall
        }
        return true;
    }

    /// <summary>Real radius of a body, also when it is giant.</summary>
    private static float GetRadius(Rigidbody2D body)
    {
        return body.GetComponent<Collider2D>().bounds.extents.x;
    }
}
