using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The player. Moves with WASD / Arrow Keys, always faces the way it is moving,
/// shoots projectiles with Space, picks up coins, and takes damage from enemies.
/// </summary>
public class ThirdPersonController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;

    [Header("Health")]
    [SerializeField] private int playerHealth = 100;

    [Header("Shooting")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    private InputSystem_Actions inputActions;
    private bool isDead = false;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    void Update()
    {
        // TODO: Stop the player from moving or shooting once they are dead.

        // TODO: Move the player along the ground using the Move action and the speed variable.
        //       Hint: The Move action gives a Vector2. The ground is the x and z axes, not x and y.
        //       Hint: Move in world space so W always moves the same way on screen.

        // TODO: Make the player face the direction they are moving.
        //       Hint: Only turn while a key is held, or the player snaps back to a default facing.

        // TODO: Call Shoot() when Space is pressed.
        //       Hint: Fire once per press, not every frame the key is held.
    }

    /// <summary>
    /// Spawns one projectile facing the same way the player is facing.
    /// </summary>
    private void Shoot()
    {
        // TODO: Spawn the projectilePrefab at the firePoint, facing the same way as the player.
        GameObject projectileInstance = Instantiate(projectilePrefab);
    }

    /// <summary>
    /// Called by an Enemy when it reaches the player.
    /// </summary>
    public void TakeDamage(int damage)
    {
        // TODO: Lower playerHealth by damage and log the new health.

        // TODO: Call Die() when playerHealth reaches zero or below.
    }

    /// <summary>
    /// Stops the player and tells the GameManager the game is lost.
    /// </summary>
    private void Die()
    {
        // TODO: Mark the player as dead and tell the GameManager the player died.
        IsDead();
    }

    public bool IsDead()
    {
        return isDead;
    }

    private void OnTriggerEnter(Collider other)
    {
        // TODO: When the player walks into a coin, add its value to the GameManager's score and destroy the coin.
    }
}
