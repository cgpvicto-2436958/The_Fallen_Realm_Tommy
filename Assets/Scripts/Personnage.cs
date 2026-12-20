using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Personnage : MonoBehaviour
{
    [SerializeField] private int degats;
    [SerializeField] private int pvMax = 100;

    [SerializeField] private ControllerInterface controllerInterface;
    [SerializeField] private Boss boss;

    private MachineEtatsJoueur machineEtats;
    private StarterAssets.ThirdPersonController controleur;

    [SerializeField] private Transform pointRespawn;

    [SerializeField] private float porteeAttaque = 3.5f;
    [SerializeField] private float angleMax = 90f;

    [SerializeField] private PersonnageData personnageSansCasque;
    [SerializeField] private PersonnageData personnageAvecCasque;
    [SerializeField] private EpeeData epeeActuelle;

    [SerializeField] private EpeeData epeeStage2;
    [SerializeField] private EpeeData epeeDev;

    [SerializeField] private EpeeData epeeNormale;

    [SerializeField] private InputActionAsset inputActionsMaison;

    private InputActionMap joueur;
    private InputAction interagirAction;

    private Transform pointAttacheEpee;
    private GameObject modeleEpeeActuel;

    private int pv;
    private bool invulnerabilite;

    private bool EstMort => machineEtats != null && machineEtats.EtatActuel == EtatJoueur.Mort;

    private PersonnageAnimatorController controllerAnim;
    private GrandePorteAnimatorController controllerAnimGrandePorte;
    private MiniPorteAnimatorController controllerAnimMiniPorte;

    private GameObject modeleActuelDansScene;

    private CharacterController controllerPersonnage;
    private Vector3 positionDepart;
    private Quaternion rotationDepart;

    private bool possedeArmure;

    private Dictionary<string, string> tipsParTag;
    private Dictionary<string, (Action action, string message)> coffresParTag;    
    private string coffreEnPortee;

    /// <summary>
    /// se fait une fois au lancement, prépare tout les objets liés au joueur pour commencer
    /// </summary>
    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (controllerAnim == null)
            controllerAnim = GetComponent<PersonnageAnimatorController>();

        if (boss == null)
            boss = FindFirstObjectByType<Boss>();

        machineEtats = GetComponent<MachineEtatsJoueur>();
        if (machineEtats == null)
            Debug.LogWarning("Il manque le script MachineEtatsJoueur sur le joueur");

        controleur = GetComponent<StarterAssets.ThirdPersonController>();
        if (controleur == null)
            Debug.LogWarning("Il manque le script ThirdPersonController sur le joueur");

        controllerPersonnage = GetComponent<CharacterController>();
        positionDepart = transform.position;
        rotationDepart = transform.rotation;

        if (machineEtats != null)
            machineEtats.EtatChange += SurChangementEtat;

        pv = personnageSansCasque.pointsDeVie;
        ChangerModele(personnageSansCasque);
        ChangerEpee(epeeNormale);

        controllerInterface.ChangerRemplissageJoueur((float)pv / pvMax);
    }

    /// <summary>
    /// Se fait une fois avant le lancement du jeu initialise les dictionnaires et l'action interagir
    /// </summary>
    private void Awake()
    {
        joueur = inputActionsMaison.FindActionMap("Joueur");
        interagirAction = joueur.FindAction("Interagir");

        tipsParTag = new Dictionary<string, string>
        {
            { "tipBouger",    "Appuyez sur wasd pour bouger" },
            { "Attaque",      "Cliquez pour attaquer" },
            { "tipSaut",      "Appuyez sur espace pour sauter" },
            { "tipAccroupir", "Appuyez sur control gauche pour s'accroupir" },
            { "tipMaison",    "Vous devriez peut être aller voir la maison"}
        };

        coffresParTag = new Dictionary<string, (Action, string)>
        {
            { "CoffreArmure",      (RecupererCasque, "Vous Avez obtenu une armure") },
            { "CoffreEpeeStage2",  (AmeliorerEpee,   "Vous avez trouvé une nouvelle épée") },
            { "CoffreEpeeDev",     (ActiverEpeeDev,  "Vous avez trouvé l'épée du développeur !") }
        };
    }

    /// <summary>
    /// Enlève la possibilité au joueur de changer d'état
    /// </summary>
    private void OnDestroy()
    {
        if (machineEtats != null)
            machineEtats.EtatChange -= SurChangementEtat;
    }

    /// <summary>
    /// active l'actionMap joueur
    /// </summary>
    private void OnEnable()
    {
        joueur.Enable();
    }

    /// <summary>
    /// Désactive l'action map joueur
    /// </summary>
    private void OnDisable()
    {
        joueur.Disable();
    }

    /// <summary>
    /// Se fait une fois par frame détecte une interaction avec un coffre
    /// </summary>
    void Update()
    {
        if (coffreEnPortee != null && interagirAction.WasPressedThisFrame())
        {
            var coffre = coffresParTag[coffreEnPortee];
            coffre.action();
            controllerInterface.ChangerTipsTexte(coffre.message);
        }
    }

    /// <summary>
    /// permet au joueur de recevoir des dégats
    /// </summary>
    /// <param name="degatsRecus">Le nombre de dégats recus</param>
    public void RecevoirDegats(int degatsRecus)
    {
        if (EstMort || invulnerabilite)
            return;

        pv -= degatsRecus;

        if (possedeArmure && pv < pvMax / 2)
        {
            possedeArmure = false;
            ChangerModele(personnageSansCasque);
        }

        if (pv <= 0)
        {
            pv = 0;
        }

        controllerInterface.ChangerRemplissageJoueur((float)pv / pvMax);

        if (machineEtats != null)
            machineEtats.MettreAJour(pv, pvMax);
    }

    /// <summary>
    /// Gère le changement d'état
    /// </summary>
    /// <param name="nouvelEtat">Le nouvel état du joueur</param>
    private void SurChangementEtat(EtatJoueur nouvelEtat)
    {
        switch (nouvelEtat)
        {
            case EtatJoueur.Mort:
                GererMort();
                break;

            case EtatJoueur.MidLife:
                Debug.Log("Le joueur est sous la moitié de sa vie");
                break;

            case EtatJoueur.Vivant:
                break;
        }
    }

    /// <summary>
    /// Gère la mort du joueur
    /// </summary>
    private void GererMort()
    {
        if (controleur != null)
            controleur.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        controllerInterface.AfficherEcranMort();

        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    /// <summary>
    /// Fait réapparaitre le joueur avec l'état de départ
    /// </summary>
    public void Reapparaitre()
    {
        if (!EstMort)
            return;

        Vector3 position = pointRespawn != null ? pointRespawn.position : positionDepart;
        Quaternion rotation = pointRespawn != null ? pointRespawn.rotation : rotationDepart;

        controllerPersonnage.enabled = false;
        transform.SetPositionAndRotation(position, rotation);
        controllerPersonnage.enabled = true;

        pv = pvMax;
        controllerInterface.ChangerRemplissageJoueur((float)pv / pvMax);

        if (machineEtats != null)
            machineEtats.MettreAJour(pv, pvMax / 2);

        controllerInterface.CacherEcranMort();

        Time.timeScale = 1f;
        AudioListener.pause = false;

        controllerInterface.AfficherBarreBoss(false);

        if (boss != null)
            boss.Reinitialiser();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (controleur != null)
            controleur.enabled = true;
    }

    /// <summary>
    /// Permet au joueur de frapper un ennemi
    /// </summary>
    public void Frapper()
    {
        if (EstMort || boss == null) return;

        Vector3 versBoss = boss.transform.position - transform.position;
        versBoss.y = 0f;

        bool assezProche = versBoss.magnitude <= porteeAttaque;
        bool devant = Vector3.Angle(transform.forward, versBoss) <= angleMax;

        Debug.Log("Distance = " + versBoss.magnitude + " (portée " + porteeAttaque + "), angle = " + Vector3.Angle(transform.forward, versBoss) + " (max " + angleMax + ")");

        if (assezProche && devant)
        {
            boss.RecevoirDegats(epeeActuelle.degats);
        }
    }

    /// <summary>
    /// Détecte l'entrée dans un trigger et trouve dans lequel le joueur est entré
    /// </summary>
    /// <param name="other">L'autre objet dans la collision</param>
    private void OnTriggerEnter(Collider other)
    {
        if (coffresParTag.ContainsKey(other.tag))
            coffreEnPortee = other.tag;

        if (GererPorte(other, true) || coffresParTag.ContainsKey(other.tag))
        {
            controllerInterface.ChangerTipsTexte("Appuyez sur e pour interagir");
        }
        else if (other.CompareTag("Zone Boss"))
        {
            controllerInterface.AfficherBarreBoss(true);
        }
    }

    /// <summary>
    /// Détecte quand le joueur reste dans un trigger et trouve le bon message pour chaque tag
    /// </summary>
    /// <param name="other">L'autre objet dans la collision</param>
    private void OnTriggerStay(Collider other)
    {
        if (tipsParTag.TryGetValue(other.tag, out string tip))
        {
            controllerInterface.ChangerTipsTexte(tip);
        }
    }

    /// <summary>
    /// Détecte quand le joueur quitte un trigger
    /// </summary>
    /// <param name="other">l'autre objet qui quitte la collision</param>
    private void OnTriggerExit(Collider other)
    {
        if (coffreEnPortee != null && other.tag == coffreEnPortee)
            coffreEnPortee = null;

        if (GererPorte(other, false)
            || tipsParTag.ContainsKey(other.tag)
            || coffresParTag.ContainsKey(other.tag))
        {
            controllerInterface.ResetTipsTexte();
        }
    }

    /// <summary>
    /// Gère la portée entre le joueur et les portes
    /// </summary>
    /// <param name="other">l'autre objet</param>
    /// <param name="proche">si le joueur est près de la porte ou non</param>
    /// <returns>Si l'autre collider est une porte</returns>
    private bool GererPorte(Collider other, bool proche)
    {
        if (other.CompareTag("MiniPorte"))
        {
            if (proche)
                controllerAnimMiniPorte = other.GetComponentInParent<MiniPorteAnimatorController>();

            if (controllerAnimMiniPorte != null)
                controllerAnimMiniPorte.joueurProche = proche;

            return true;
        }

        if (other.CompareTag("GrandePorte"))
        {
            if (proche)
                controllerAnimGrandePorte = other.GetComponentInParent<GrandePorteAnimatorController>();

            if (controllerAnimGrandePorte != null)
                controllerAnimGrandePorte.joueurProche = proche;

            return true;
        }

        return false;
    }

    /// <summary>
    /// Change le modèle de scriptableObject du joueur
    /// </summary>
    /// <param name="donnees">Les données liées au personnage</param>
    private void ChangerModele(PersonnageData donnees)
    {
        if (donnees == null || donnees.modele == null)
        {
            Debug.LogError("Les données du personnage ou son modèle sont manquants.");
            return;
        }

        GameObject nouveauModele = Instantiate(donnees.modele, transform);

        nouveauModele.transform.localPosition = Vector3.zero;
        nouveauModele.transform.localRotation = Quaternion.identity;
        nouveauModele.transform.localScale = Vector3.one;

        Animator nouvelAnimator = nouveauModele.GetComponentInChildren<Animator>();

        if (nouvelAnimator == null)
        {
            Debug.LogError("Aucun Animator trouvé sur le nouveau modèle.");
            Destroy(nouveauModele);
            return;
        }

        controllerAnim.ChangerAnimator(nouvelAnimator);

        pointAttacheEpee = null;

        foreach (Transform enfant in nouveauModele.GetComponentsInChildren<Transform>(true))
        {
            if (enfant.name == "sword")
            {
                pointAttacheEpee = enfant;
                break;
            }
        }

        if (pointAttacheEpee == null)
            Debug.LogError("Impossible de trouver sword dans le modèle.");

        ChangerEpee(epeeActuelle);

        if (modeleActuelDansScene != null)
            Destroy(modeleActuelDansScene);

        modeleActuelDansScene = nouveauModele;
    }

    /// <summary>
    /// Fait récupérer l'armure au joueur
    /// </summary>
    public void RecupererCasque()
    {
        if (possedeArmure) return;

        possedeArmure = true;
        pv = pvMax;

        ChangerModele(personnageAvecCasque);

        controllerInterface.ChangerRemplissageJoueur((float)pv / pvMax);

        if (machineEtats != null)
            machineEtats.MettreAJour(pv, pvMax);
    }

    /// <summary>
    /// Fait changer d'épée au joueur
    /// </summary>
    /// <param name="donnees">Les données de l'épée</param>
    private void ChangerEpee(EpeeData donnees)
    {
        if (donnees == null || donnees.modele == null)
        {
            Debug.LogError("Les données ou le modèle de l'épée sont manquants.");
            return;
        }

        if (modeleEpeeActuel != null)
            Destroy(modeleEpeeActuel);

        modeleEpeeActuel = Instantiate(donnees.modele, pointAttacheEpee);

        modeleEpeeActuel.transform.localPosition = Vector3.zero;
        modeleEpeeActuel.transform.localRotation = Quaternion.identity;
        modeleEpeeActuel.transform.localScale = Vector3.one;
    }

    /// <summary>
    /// Améliore l'épée du joueur
    /// </summary>
    public void AmeliorerEpee()
    {
        epeeActuelle = epeeStage2;
        ChangerEpee(epeeActuelle);
    }

    /// <summary>
    /// Active l'épée de développeur
    /// </summary>
    public void ActiverEpeeDev()
    {
        ChangerEpee(epeeDev);
        epeeActuelle = epeeDev;
    }
}