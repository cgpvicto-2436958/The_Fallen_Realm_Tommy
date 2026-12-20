using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Boss : MonoBehaviour
{
    [SerializeField] private float vitesse = 2f;
    [SerializeField] private float vitesseRotation = 5f;
    [SerializeField] private float rayonDetection = 15f;
    [SerializeField] private float distanceAttaque = 2.5f;

    [SerializeField] private float dureeAttaque = 1.5f;
    [SerializeField] private float delaiEntreAttaques = 2f;

    [SerializeField] private int degatsAttaque = 10;
    [SerializeField] private float delaiImpact = 0.7f;
    [SerializeField] private float margePortee = 0.5f;

    [SerializeField] private int pvMax = 200;
    [SerializeField] private ControllerInterface controllerInterface;

    [SerializeField] private UnityEvent evenementAttaque;

    private int pv;
    private bool vivant;

    private Animator animator;
    private Transform positionJoueur;

    private Personnage joueur;

    private Coroutine coroutineAttaque;

    /// <summary>
    /// S'exécute une fois au commencement du jeu
    /// </summary>
    private void Start()
    {
        animator = GetComponent<Animator>();

        pv = pvMax;
        vivant = true;

        if (controllerInterface != null)
        {
            controllerInterface.ChangerRemplissageBoss((float)pv / pvMax);
        }

        GameObject objetJoueur = GameObject.FindGameObjectWithTag("Joueur");
        if (objetJoueur != null)
        {
            joueur = objetJoueur.GetComponent<Personnage>();
            if (joueur == null)
            {
                joueur = objetJoueur.GetComponentInParent<Personnage>();
            }
            if (joueur == null)
            {
                joueur = objetJoueur.GetComponentInChildren<Personnage>();
            }

            if (joueur == null)
            {
                Debug.LogWarning("Le joueur n'a pas de script Personnage");
            }

            positionJoueur = objetJoueur.transform;
        }
        else
        {
            Debug.LogWarning("Aucun objet avec le tag Joueur trouvé");
        }


    }

    /// <summary>
    /// S'exécute 1 fois par frame
    /// </summary>
    private void Update()
    {
        if (!vivant || positionJoueur == null) return;

        Vector3 versJoueur = positionJoueur.position - transform.position;
        versJoueur.y = 0f;
        float distance = versJoueur.magnitude;

        if (distance > rayonDetection)
        {
            ArreterAttaque();

            ChangerEtat(true, false, false);
        }
        else if (distance > distanceAttaque)
        {
            ArreterAttaque();

            Tourner(versJoueur);
            transform.position += versJoueur.normalized * vitesse * Time.deltaTime;
            ChangerEtat(false, true, false);
        }
        else
        {
            Tourner(versJoueur);

            if (coroutineAttaque == null)
            {
                coroutineAttaque = StartCoroutine(CycleAttaque());
            }
        }
    }

    /// <summary>
    /// Méthode permettant au boss de recevoir des dégats et gère sa mort
    /// </summary>
    /// <param name="degatsRecus"></param>
    public void RecevoirDegats(int degatsRecus)
    {
        if (!vivant) return;

        pv -= degatsRecus;

        if (pv <= 0)
        {
            pv = 0;
            vivant = false;

            ArreterAttaque();
            ChangerEtat(true, false, false);
            controllerInterface.ChangerBossBattu("ENNEMI ABATTU");
            controllerInterface.ChangerTipsTexte("Merci d'avoir joué à la béta de The Fallen Realm");
            controllerInterface.ResetNomBoss();
            controllerInterface.AfficherBarreBoss(false);
            gameObject.SetActive(false);
        }

        if (controllerInterface != null)
        {
            controllerInterface.ChangerRemplissageBoss((float)pv / pvMax);
        }
    }

    /// <summary>
    /// Réinitialise le boss avec son état d'origine
    /// </summary>
    public void Reinitialiser()
    {
        if (!vivant) return;

        pv = pvMax;

        if (controllerInterface != null)
        {
            controllerInterface.ChangerRemplissageBoss((float)pv / pvMax);
        }
    }

    /// <summary>
    /// Coroutine qui cycle les attaques du boss
    /// </summary>
    /// <returns>Un IEnumerator utilisé par Unity pour exécuter la coroutine</returns>
    private IEnumerator CycleAttaque()
    {
        while (true)
        {
            ChangerEtat(false, false, true);
            evenementAttaque.Invoke();

            float delai = Mathf.Clamp(delaiImpact, 0f, dureeAttaque);
            yield return new WaitForSeconds(delai);

            if (JoueurALaPortee() && joueur != null)
            {
                joueur.RecevoirDegats(degatsAttaque);
            }

            yield return new WaitForSeconds(dureeAttaque - delai);

            ChangerEtat(true, false, false);
            yield return new WaitForSeconds(delaiEntreAttaques);
        }
    }

    /// <summary>
    /// Détecte si le joueur est à la portée du boss
    /// </summary>
    /// <returns>Si le joueur est dans la portée</returns>
    private bool JoueurALaPortee()
    {
        Vector3 versJoueur = positionJoueur.position - transform.position;
        versJoueur.y = 0f;
        return versJoueur.magnitude <= distanceAttaque + margePortee;
    }

    /// <summary>
    /// Interrompt l'attaque du boss
    /// </summary>
    private void ArreterAttaque()
    {
        if (coroutineAttaque != null)
        {
            StopCoroutine(coroutineAttaque);
            coroutineAttaque = null;
        }
    }

    /// <summary>
    /// réoriente le boss dans une autre direction
    /// </summary>
    /// <param name="direction">Le vecteur où le boss doit regarder</param>
    private void Tourner(Vector3 direction)
    {
        if (direction == Vector3.zero) return;

        Quaternion cible = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, cible, vitesseRotation * Time.deltaTime);
    }

    /// <summary>
    /// Change l'état d'animation du boss
    /// </summary>
    /// <param name="idle">Le boss est immobile</param>
    /// <param name="marcher">Le boss marche</param>
    /// <param name="attaquer">Le boss attaque</param>
    private void ChangerEtat(bool idle, bool marcher, bool attaquer)
    {
        animator.SetBool("idle", idle);
        animator.SetBool("marcher", marcher);
        animator.SetBool("attaquer", attaquer);
    }
}