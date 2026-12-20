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

    /// <summary>
    /// Se fait une fois avant le début du jeu
    /// </summary>
    private void Awake()
    {
        joueur = inputActionsMaison.FindActionMap("Joueur");
        interagirAction = joueur.FindAction("Interagir");
    }

    /// <summary>
    /// Se fait chaque fois que le script est activé, active l'Action Map Joueur pour pouvoir lire les actions
    /// </summary>
    private void OnEnable()
    {
        joueur.Enable();
    }

    /// <summary>
    /// Se fait chaque fois que le script est désactivé ou détruit, désactive l'Action Map Joueur
    /// </summary>
    private void OnDisable()
    {
        joueur.Disable();
    }

    /// <summary>
    /// Se fait une fois par frame et détecte si le joueur a interagi avec la porte cette frame 
    /// </summary>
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
