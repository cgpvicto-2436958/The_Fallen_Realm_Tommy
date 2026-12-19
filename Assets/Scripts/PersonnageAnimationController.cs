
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

    private void Awake()
    {
        joueur = inputActionsMaison.FindActionMap("Joueur");
        attaquerAction = joueur.FindAction("Attaquer");
        pencherAction = joueur.FindAction("Pencher");

        if (personnage == null)
            personnage = GetComponent<Personnage>();
    }

    private void OnEnable()
    {
        joueur.Enable();
    }

    private void OnDisable()
    {
        joueur.Disable();
    }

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

    private void MettreAJourParametres()
    {
        Vector3 velocite = personnageController.velocity;
        float vitesse = new Vector2(velocite.x, velocite.z).magnitude;

        animator.SetFloat("Vitesse", vitesse);
        animator.SetBool("AuSol", personnageController.isGrounded);
        animator.SetBool("Sprint", inputs.sprint && inputs.move != Vector2.zero);
        animator.SetFloat("Y", velocite.y);
    }

    private void GererSaut()
    {
        if (inputs.jump && !sautPrecedent && (personnageController.isGrounded || auSolPrecedent))
        {
            animator.SetTrigger("Saut");
        }

        sautPrecedent = inputs.jump;
        auSolPrecedent = personnageController.isGrounded;
    }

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
            Debug.LogWarning("Combo annulé : l'Animator n'a pas changé d'attaque. Vérifie la flèche vers l'attaque suivante (Combo Equals 2 ou 3, Has Exit Time décoché).");
            TerminerCombo();
        }
    }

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
                Debug.LogWarning("Combo annulé : l'Animator n'est jamais entré dans un état avec le Tag 'Attaque'. Vérifie le Tag des 3 états d'attaque et la flèche vers Attack_A_1.");
                TerminerCombo();
            }
        }
    }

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

    private void PasserAttaqueSuivante(AnimatorStateInfo etat)
    {
        comboActuel++;
        clicEnAttente = false;
        attenteNouvelEtat = true;
        hashEtatDepart = etat.fullPathHash;
        minuteurChangement = 0f;

        animator.SetInteger("Combo", comboActuel);
    }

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

    public void ChangerAnimator(Animator nouvelAnimator)
    {
        animator = nouvelAnimator;
    }
}
