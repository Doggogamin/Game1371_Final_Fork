using UnityEngine;

/// <summary>
/// Chases the player at a steady speed while always facing them.
/// Damages the player and destroys itself on contact.
/// When killed by projectiles it drops a coin.
/// Used by two prefabs: a basic enemy and a stronger variant that takes more hits.
/// </summary>
public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private int damage = 10;
    [SerializeField] private int health = 1;
    [SerializeField] private GameObject coinPrefab;
    private Transform target;

    void Update()
    {
        // TODO: Move toward the target at a constant speed using the speed variable.
        //       The enemy must not speed up or slow down as it gets closer.
        //       Hint: Lerp eases in and slows down near the target. Look for a Vector3 method
        //       that moves a fixed maximum distance each frame instead.
        //       Hint: Use the enemy's own height for the target position so it doesn't tilt or sink.

        // TODO: Make the enemy face the target.
        //       Hint: Transform has a method that turns an object to look at a position.
        transform.LookAt(target);
    }

    /// <summary>
    /// The GameManager calls this right after spawning the enemy.
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        // TODO: Store newTarget so the enemy knows what to chase.
        target = newTarget;
    }

    /// <summary>
    /// Called by a Projectile that hits this enemy.
    /// </summary>
    public void TakeHit(int amount)
    {
        // TODO: Lower health by amount and call Die() when it reaches zero or below.
        health -= amount;
        if(health <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Drops this enemy's coin where it died, then removes the enemy.
    /// </summary>
    private void Die()
    {
        // TODO: Spawn the coinPrefab where the enemy is, then destroy the enemy.
        GameObject coinInstance = Instantiate(coinPrefab);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // TODO: When the enemy touches the player, deal damage to the player and destroy the enemy without dropping a coin.
        
    }
}
