using UnityEngine;

namespace TopDown.Movement
{
    public class rotator : MonoBehaviour
    {
        [Header("Rotation")]
        [SerializeField] private float rotationSpeed = 5f;
        public void RotateTowards(Vector3 targetPosition)
        {
            Vector3 direction = targetPosition - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0, 0, angle - 90);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}