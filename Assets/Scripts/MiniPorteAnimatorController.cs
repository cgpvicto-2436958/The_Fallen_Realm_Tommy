using UnityEngine;
using UnityEngine.InputSystem;

public class MiniPorteAnimatorController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private InputActionAsset inputActionsMaison;

    private InputActionMap joueur;
    private InputAction interagirAction;

    public bool joueurProche;
    private bool porteOuverte;

    /// <summary>
    /// Se fait une fois avant le lancement du jeu
    /// </summary>
    private void Awake()
    {
        joueur = inputActionsMaison.FindActionMap("Joueur");
        interagirAction = joueur.FindAction("Interagir");
    }

    /// <summary>
    /// active l'actionMap du joueur
    /// </summary>
    private void OnEnable()
    {
        joueur.Enable();
    }

    /// <summary>
    /// Désactive l'actionMap du joueur
    /// </summary>
    private void OnDisable()
    {
        joueur.Disable();
    }

    /// <summary>
    /// Se fait une fois par frame détecte l'interaction
    /// </summary>
    private void Update()
    {
        if (!joueurProche)
            return;

        if (interagirAction.WasPressedThisFrame())
        {
            porteOuverte = !porteOuverte;
            animator.SetBool("ouvert", porteOuverte);
        }
    }
}
