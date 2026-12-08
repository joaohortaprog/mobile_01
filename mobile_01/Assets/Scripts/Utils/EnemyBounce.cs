using UnityEngine;

public class EnemyBounce : MonoBehaviour
{
    public string tagToCheckPlayer = "Player";

    [SerializeField] private BounceHelper _bounceHelper;
    [SerializeField] private MovementHelper _movementHelper;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag(tagToCheckPlayer))
        {
            if (_movementHelper != null)
            {
                _movementHelper.StopMovement();
            }

            if (_bounceHelper != null)
            {
                _bounceHelper.Bounce();
            }
        }
    }
}