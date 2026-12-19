using UnityEngine;
using UnityEngine.InputSystem;

public class MenuPause : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActionsMaison;

    private ControllerInterface controllerInterface;

    private InputAction menuAction;
    private StarterAssets.ThirdPersonController controleur;
    private bool enPause;

    private void Awake()
    {
        controllerInterface = GetComponent<ControllerInterface>();
        if (controllerInterface == null)
        {
            Debug.LogWarning("MenuPause doit être sur le même objet que ControllerInterface");
        }

        InputActionMap joueur = inputActionsMaison.FindActionMap("Joueur");
        menuAction = joueur.FindAction("Menu");

        if (menuAction == null)
        {
            Debug.LogWarning("L'action Menu est introuvable dans la map Joueur");
        }
    }

    private void Start()
    {
        controleur = FindFirstObjectByType<StarterAssets.ThirdPersonController>();
    }

    private void OnEnable()
    {
        if (menuAction != null)
            menuAction.Enable();
    }

    private void OnDisable()
    {
        if (menuAction != null)
            menuAction.Disable();
    }

    private void Update()
    {
        if (menuAction == null || !menuAction.WasPressedThisFrame())
            return;

        if (enPause)
        {
            Reprendre();
        }
        else
        {
            MettreEnPause();
        }
    }

    private void MettreEnPause()
    {
        if (Time.timeScale == 0f)
            return;

        enPause = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (controleur != null)
            controleur.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        controllerInterface.AfficherMenuPause();
    }

    public void Reprendre()
    {
        if (!enPause)
            return;

        enPause = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (controleur != null)
            controleur.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        controllerInterface.CacherMenuPause();
    }

    public void Quitter()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}