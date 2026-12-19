using UnityEngine;

[CreateAssetMenu(fileName = "NouveauPersonnage", menuName = "Jeu/Personnage")]
public class PersonnageData : ScriptableObject
{
    public int pointsDeVie;
    public GameObject modele;
}
