using UnityEngine;

[CreateAssetMenu(fileName = "NouvelleEpee", menuName = "Jeu/Epee")]

//Classe de scriptable object pour les épées
public class EpeeData : ScriptableObject
{
    public int degats;
    public GameObject modele;
}