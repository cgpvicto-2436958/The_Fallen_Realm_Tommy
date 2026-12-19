using UnityEngine;
using UnityEngine.InputSystem;

public class GrandePorteAnimatorController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private InputActionAsset inputActionsMaison;

    private InputActionMap joueur;
    private InputAction interagirAction;

    public bool joueurProche;
    private bool porteOuverte;

    private void Awake()
    {
        joueur = inputActionsMaison.FindActionMap("Joueur");
        interagirAction = joueur.FindAction("Interagir");
    }

    private void OnEnable()
    {
        joueur.Enable();
    }

    private void OnDisable()
    {
        joueur.Disable();
    }

    private void Update()
    {
        if (!joueurProche)
            return;

        if (interagirAction.WasPressedThisFrame())
        {
            porteOuverte = !porteOuverte;
            animator.SetBool("Ouvert", porteOuverte);
        }
    }
}
