using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class GodCameraMovement : MonoBehaviour
{
    [Header("Réglages")]
    public float vitesseDeplacement = 5.0f;

    [Header("Input")]
    public InputActionProperty inputMouvement;

    private CharacterController cc;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 1. INPUT
        Vector2 input = inputMouvement.action?.ReadValue<Vector2>() ?? Vector2.zero;

        // Fallback Clavier
        if (input == Vector2.zero)
        {
            if (Input.GetKey(KeyCode.UpArrow)) input.y = 1;
            if (Input.GetKey(KeyCode.DownArrow)) input.y = -1;
            if (Input.GetKey(KeyCode.LeftArrow)) input.x = -1;
            if (Input.GetKey(KeyCode.RightArrow)) input.x = 1;
        }

        if (input.magnitude >= 0.1f)
        {
            Vector3 forward = Camera.main.transform.forward;
            Vector3 right = Camera.main.transform.right;

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 directionFinale = (forward * input.y) + (right * input.x);

            // >> CHANGEMENT ICI <<
            // On utilise 'unscaledDeltaTime' pour bouger même si le jeu est en PAUSE.
            cc.Move(directionFinale * vitesseDeplacement * Time.unscaledDeltaTime);
        }

        // 2. SÉCURITÉ ANTI-ROLL
        Vector3 rotationActuelle = transform.rotation.eulerAngles;
        if (Mathf.Abs(rotationActuelle.z) > 0.1f || Mathf.Abs(rotationActuelle.x) > 0.1f)
        {
            transform.rotation = Quaternion.Euler(0, rotationActuelle.y, 0);
        }
    }
}