
using UnityEngine;
using UnityEngine.InputSystem;

public class PersonnageAnimatorController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private CharacterController personnageController;
    [SerializeField] private StarterAssets.StarterAssetsInputs inputs;
    [SerializeField] private InputActionAsset inputActionsMaison;

    [Header("Combo")]
    [Tooltip("À partir de quel moment (0 à 1) de l'animation on décide : clic reçu = attaque suivante, sinon fin du combo")]
    [SerializeField, Range(0f, 1f)] private float seuilFinCombo = 0.5f;

    [Tooltip("Si le combo est lancé mais que l'Animator n'entre jamais dans une attaque, on le réinitialise après ce délai (en secondes)")]
    [SerializeField] private float delaiSecurite = 0.5f;

    [Tooltip("À quel moment (0 à 1) de l'animation d'attaque le coup touche. Doit être plus petit que Seuil Fin Combo, sinon le coup n'est jamais donné")]
    [SerializeField, Range(0f, 1f)] private float seuilImpact = 0.3f;

    private InputActionMap joueur;
    private InputAction attaquerAction;
    private InputAction pencherAction;

    [SerializeField] private Personnage personnage;

    private bool sautPrecedent;
    private bool auSolPrecedent;

    private int comboActuel;
    private bool clicEnAttente;

    private int dernierComboFrappe;

    private bool attaqueCommencee;
    private float minuteurSecurite;

    private bool attenteNouvelEtat;
    private int hashEtatDepart;
    private float minuteurChangement;

    public bool mourir;

    /// <summary>
    /// Se fait une fois avant le début trouve les actions et le personnage
    /// </summary>
    private void Awake()
    {
        joueur = inputActionsMaison.FindActionMap("Joueur");
        attaquerAction = joueur.FindAction("Attaquer");
        pencherAction = joueur.FindAction("Pencher");

        if (personnage == null)
            personnage = GetComponent<Personnage>();
    }

    /// <summary>
    /// Active l'actionMap du joueur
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
    /// Se fait une fois par frame, surveille tout ce qui est lié aux animations
    /// </summary>
    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        MettreAJourParametres();
        GererSaut();
        GererClic();

        AnimatorStateInfo etat = animator.GetCurrentAnimatorStateInfo(0);
        bool enTransition = animator.IsInTransition(0);

        bool dansAttaque = etat.IsTag("Attaque")
            || (enTransition && animator.GetNextAnimatorStateInfo(0).IsTag("Attaque"));

        GererAttenteNouvelEtat(etat, enTransition);
        SurveillerCombo(dansAttaque, enTransition);
        GererImpact(etat, enTransition);
        GererFinAttaque(etat, enTransition);

        if (pencherAction.IsPressed())
        {
            animator.SetBool("Baisse", true);
        }
        else
        {
            animator.SetBool("Baisse", false);
        }
    }

    /// <summary>
    /// met à jour les paramêtres de l'animateur
    /// </summary>
    private void MettreAJourParametres()
    {
        Vector3 velocite = personnageController.velocity;
        float vitesse = new Vector2(velocite.x, velocite.z).magnitude;

        animator.SetFloat("Vitesse", vitesse);
        animator.SetBool("AuSol", personnageController.isGrounded);
        animator.SetBool("Sprint", inputs.sprint && inputs.move != Vector2.zero);
        animator.SetFloat("Y", velocite.y);
    }

    /// <summary>
    /// Gère le saut du joueur
    /// </summary>
    private void GererSaut()
    {
        if (inputs.jump && !sautPrecedent && (personnageController.isGrounded || auSolPrecedent))
        {
            animator.SetTrigger("Saut");
        }

        sautPrecedent = inputs.jump;
        auSolPrecedent = personnageController.isGrounded;
    }

    /// <summary>
    /// Gère le clic du joueur
    /// </summary>
    private void GererClic()
    {
        if (!attaquerAction.WasPressedThisFrame())
        {
            return;
        }

        if (comboActuel == 0)
        {
            if (personnageController.isGrounded)
            {
                comboActuel = 1;
                animator.SetInteger("Combo", comboActuel);
            }
        }
        else if (comboActuel < 3)
        {
            clicEnAttente = true;
        }
    }

    /// <summary>
    /// Après une demande de combo, attend que l'Animator passe vraiment à l'attaque suivante, et annule le combo s'il ne change pas à temps
    /// </summary>
    /// <param name="etat">L'état actuel</param>
    /// <param name="enTransition">Si l'animator est en train de changer d'état</param>
    private void GererAttenteNouvelEtat(AnimatorStateInfo etat, bool enTransition)
    {
        if (!attenteNouvelEtat)
        {
            return;
        }

        if (!enTransition && etat.fullPathHash != hashEtatDepart)
        {
            attenteNouvelEtat = false;
            minuteurChangement = 0f;
            return;
        }

        minuteurChangement += Time.deltaTime;

        if (minuteurChangement >= delaiSecurite)
        {
            TerminerCombo();
        }
    }

    /// <summary>
    /// Surveille le combo en cours et le termine quand l'attaque est finie, ou si l'Animator n'entre jamais dans une attaque
    /// </summary>
    /// <param name="dansAttaque">Si l'animator est en train de jouer une attauqe</param>
    /// <param name="enTransition">Si l'animator est en transition</param>
    private void SurveillerCombo(bool dansAttaque, bool enTransition)
    {
        if (comboActuel == 0)
        {
            return;
        }

        if (dansAttaque)
        {
            attaqueCommencee = true;
            minuteurSecurite = 0f;
        }
        else if (attaqueCommencee && !enTransition)
        {
            TerminerCombo();
        }
        else if (!attaqueCommencee)
        {
            minuteurSecurite += Time.deltaTime;

            if (minuteurSecurite >= delaiSecurite)
            {
                TerminerCombo();
            }
        }
    }

    /// <summary>
    ///  Déclenche le coup (Frapper) une seule fois par attaque, quand l'animation atteint le moment de l'impact
    /// </summary>
    /// <param name="etat">État actuel de l'animator</param>
    /// <param name="enTransition">si l'animator est en transition</param>
    private void GererImpact(AnimatorStateInfo etat, bool enTransition)
    {
        if (comboActuel == 0 || attenteNouvelEtat || enTransition || !etat.IsTag("Attaque"))
        {
            return;
        }

        if (dernierComboFrappe == comboActuel)
        {
            return;
        }

        float seuil = Mathf.Min(seuilImpact, seuilFinCombo);

        if (etat.normalizedTime < seuil)
        {
            return;
        }

        dernierComboFrappe = comboActuel;

        if (personnage != null)
        {
            personnage.Frapper();
        }
    }

    /// <summary>
    /// Gère la fin d'une attaque et si on doit terminer le combo ou continuer
    /// </summary>
    /// <param name="etat">État actuel de l'animator</param>
    /// <param name="enTransition">Si l'animator est en transition</param>
    private void GererFinAttaque(AnimatorStateInfo etat, bool enTransition)
    {
        if (comboActuel == 0 || attenteNouvelEtat || enTransition || !etat.IsTag("Attaque"))
        {
            return;
        }

        if (etat.normalizedTime < seuilFinCombo)
        {
            return;
        }

        if (clicEnAttente && comboActuel < 3)
        {
            PasserAttaqueSuivante(etat);
        }
        else
        {
            TerminerCombo();
        }
    }

    /// <summary>
    /// Passe à la prochaine attaque du combo
    /// </summary>
    /// <param name="etat">L'état actuel de l'animator</param>
    private void PasserAttaqueSuivante(AnimatorStateInfo etat)
    {
        comboActuel++;
        clicEnAttente = false;
        attenteNouvelEtat = true;
        hashEtatDepart = etat.fullPathHash;
        minuteurChangement = 0f;

        animator.SetInteger("Combo", comboActuel);
    }

    /// <summary>
    /// Termine le combo
    /// </summary>
    private void TerminerCombo()
    {
        comboActuel = 0;
        clicEnAttente = false;
        attaqueCommencee = false;
        minuteurSecurite = 0f;
        attenteNouvelEtat = false;
        minuteurChangement = 0f;

        dernierComboFrappe = 0;

        animator.SetInteger("Combo", 0);
    }

    /// <summary>
    /// Change l'animateur du joueur
    /// </summary>
    /// <param name="nouvelAnimator">Le nouvel animator</param>
    public void ChangerAnimator(Animator nouvelAnimator)
    {
        animator = nouvelAnimator;
    }
}
