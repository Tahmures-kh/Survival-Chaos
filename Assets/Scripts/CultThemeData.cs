using UnityEngine;

[CreateAssetMenu(fileName = "NewCultTheme", menuName = "Game/Cult Theme")]
public class CultThemeData : ScriptableObject
{
    [Header("Identity")]
    public string themeName;

    [Header("Colors")]
    public Color backgroundColor = new Color(0f, 0f, 0f, 0.85f);
    public Color cardColor = new Color(0.08f, 0.08f, 0.12f, 1f);
    public Color highlightedCardColor = new Color(0.18f, 0.18f, 0.25f, 1f);
    public Color pressedCardColor = new Color(0.35f, 0.25f, 0.10f, 1f);
    public Color titleColor = Color.white;
    public Color valueColor = new Color(1f, 0.84f, 0.42f, 1f);
}