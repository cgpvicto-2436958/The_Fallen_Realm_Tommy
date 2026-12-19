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

    public void Reinitialiser()
    {
        if (!vivant) return;

        pv = pvMax;

        if (controllerInterface != null)
        {
            controllerInterface.ChangerRemplissageBoss((float)pv / pvMax);
        }
    }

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

    private bool JoueurALaPortee()
    {
        Vector3 versJoueur = positionJoueur.position - transform.position;
        versJoueur.y = 0f;
        return versJoueur.magnitude <= distanceAttaque + margePortee;
    }

    private void ArreterAttaque()
    {
        if (coroutineAttaque != null)
        {
            StopCoroutine(coroutineAttaque);
            coroutineAttaque = null;
        }
    }

    private void Tourner(Vector3 direction)
    {
        if (direction == Vector3.zero) return;

        Quaternion cible = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, cible, vitesseRotation * Time.deltaTime);
    }

    private void ChangerEtat(bool idle, bool marcher, bool attaquer)
    {
        animator.SetBool("idle", idle);
        animator.SetBool("marcher", marcher);
        animator.SetBool("attaquer", attaquer);
    }
}