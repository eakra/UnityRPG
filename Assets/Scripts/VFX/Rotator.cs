using UnityEngine;

namespace RPG.VFX 
{
    public class Rotator : MonoBehaviour
    {
        [SerializeField] float rotationSpeed = 10f;
        [SerializeField] float rotationOffset = 0f;
        [SerializeField] bool rotateClockwise = true;

        private enum RotationAxis
        {
            Forward,
            Up,
            Right
        }

        [SerializeField] private RotationAxis selectedAxis = RotationAxis.Forward;

        private void Update()
        {
            Vector3 axis = selectedAxis switch
            {
                RotationAxis.Forward => Vector3.forward,
                RotationAxis.Up => Vector3.up,
                RotationAxis.Right => Vector3.right,
                _ => Vector3.forward
            };

            float direction = rotateClockwise ? -1 : 1;
            transform.Rotate(axis, direction * rotationSpeed * Time.deltaTime + rotationOffset);
        }
    }
}