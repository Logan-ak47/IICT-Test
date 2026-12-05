using UnityEngine;

/// <summary>
/// A collectible token. Spins, and reports to the GameManager when the player touches it.
/// </summary>
public class Token : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 120f;

    // Guard so a token can never be counted twice
    // (e.g. two colliders on the player entering in the same physics step).
    private bool collected;

    private void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance.TryCollect())
        {
            collected = true;
            gameObject.SetActive(false);
        }
    }

    public void ResetToken()
    {
        collected = false;
        gameObject.SetActive(true);
    }
}
