using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Mouvement")]
    [SerializeField] private float speed = 10f;

    [Header("Rotation")]
    [SerializeField] private float rotationSmoothTime = 0.1f;
    private float rotationVelocity;

    private CharacterController controller;
    private float verticalVelocity = 0f;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            // Calcul de l’angle cible
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

            // Rotation smooth
            float angle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetAngle,
                ref rotationVelocity,
                rotationSmoothTime
            );

            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            // Déplacement horizontal seulement
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            // On garde Y = 0 pour éviter tout mouvement vertical
            moveDir.y = 0f;

            controller.Move(moveDir.normalized * speed * Time.deltaTime);
        }

        // Gérer la gravité SÉPARÉMENT
        if (controller.isGrounded)
        {
            verticalVelocity = -3f;
        }
        else
        {
            verticalVelocity += Physics.gravity.y * Time.deltaTime;
        }

        // Appliquer juste la gravité
        controller.Move(new Vector3(0, verticalVelocity, 0) * Time.deltaTime);
    }
}
