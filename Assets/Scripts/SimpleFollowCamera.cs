using UnityEngine;

public class SimpleFollowCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0, 3, -8);
    [SerializeField] private float followSpeed = 10f;
    [SerializeField] private float rotationSpeed = 5f;

    [Header("Look Settings")]
    [SerializeField] private float lookAhead = 3f;
    [SerializeField] private bool useTargetRotation = true; // Следовать за поворотом машины

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Позиция камеры (всегда сзади машины в ее локальном пространстве)
        Vector3 targetPosition = target.position;
        Vector3 desiredPosition;

        if (useTargetRotation)
        {
            // Позиция с учетом поворота машины
            desiredPosition = targetPosition + target.TransformDirection(offset);
        }
        else
        {
            // Просто сзади по мировой оси Z
            desiredPosition = targetPosition + offset;
        }

        // Плавное перемещение
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // 2. Вращение камеры
        // Куда смотрим (впереди машины)
        Vector3 lookTarget = targetPosition + target.forward * lookAhead;

        // Плавный поворот
        Quaternion targetRotation = Quaternion.LookRotation(lookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}