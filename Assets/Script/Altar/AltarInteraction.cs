using UnityEngine;

public class AltarInteraction : MonoBehaviour
{
    private bool isPlayerInRange = false;
    [SerializeField] private GameObject upgradeMenu; // —сылка на меню улучшений

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (upgradeMenu != null && upgradeMenu.activeSelf)
            {
                upgradeMenu.SetActive(false);
            }
        }
    }

    private void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (upgradeMenu != null)
            {
                upgradeMenu.SetActive(true);
            }
        }
    }
}