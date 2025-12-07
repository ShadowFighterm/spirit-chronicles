using UnityEngine;
using UnityEngine.UI;

public class MapIcon : MonoBehaviour
{
    public Image iconPrefab;
    private Image iconInstance;
    private MapManager mapManager;

    void Start()
    {
        mapManager = FindFirstObjectByType<MapManager>();

        if (CompareTag("Enemy"))
        {
            iconInstance = Instantiate(iconPrefab, mapManager.enemyIconsParent);
        }
        else if (CompareTag("Powerup"))
        {
            iconInstance = Instantiate(iconPrefab, mapManager.powerupIconsParent);
        }
    }


    void Update()
    {
        if (iconInstance == null) return;

        if (mapManager.IsInRange(transform.position))
        {
            iconInstance.gameObject.SetActive(true);
            iconInstance.rectTransform.anchoredPosition = mapManager.WorldToMap(transform.position);
        }
        else
        {
            iconInstance.gameObject.SetActive(false);
        }

    }

    void OnDestroy()
    {
        if (iconInstance != null)
            Destroy(iconInstance.gameObject);
    }
}