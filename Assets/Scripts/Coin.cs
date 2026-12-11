using UnityEngine;

/// <summary>
/// A coin dropped by an enemy. The player picks it up by walking into it.
/// Used by two prefabs: a basic coin and a variant worth more points.
/// </summary>
public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 1;             
    [SerializeField] private float rotationSpeed = 120f; 

    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }

    /// <summary>
    /// How much score this coin is worth. The player reads this on pickup.
    /// </summary>
    public int GetValue()
    {
        // TODO: Return this coin's value instead of 0.
        return value;
    }
}
