using UnityEngine;
using UnityEngine.UI;

public class MapManager : MonoBehaviour
{
    public RectTransform mapArea;        // Circle background
    public Transform player;             // Player world transform
    public Image playerIcon;             // Player icon image
    public Transform enemyIconsParent;   // Assign EnemyIcons in Inspector
    public Transform powerupIconsParent; // Assign PowerupIcons in Inspector

    public float mapScale = 2f;
    public float showRange = 50f;

    void Update()
    {
        // Player always in center of map circle
        playerIcon.rectTransform.anchoredPosition = Vector2.zero;
        playerIcon.rectTransform.rotation = Quaternion.Euler(0, 0, -player.eulerAngles.y);
    }

    public Vector2 WorldToMap(Vector3 worldPos)
    {
        Vector3 offset = worldPos - player.position;
        Vector2 pos = new Vector2(offset.x, offset.z) * mapScale;

        // Clamp to circle radius
        float radius = mapArea.sizeDelta.x * 0.4f; 
        if (pos.magnitude > radius)
        {
            pos = pos.normalized * radius;
        }

        return pos;
    }


    public bool IsInRange(Vector3 worldPos)
    {
        return Vector3.Distance(player.position, worldPos) <= showRange;
    }
}