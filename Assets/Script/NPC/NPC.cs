using UnityEngine;

public abstract class NPC : MonoBehaviour
{
    [SerializeField] protected string interactionPrompt = "Нажми E для взаимодействия";
    protected bool isPlayerInRange = false;

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            ShowInteractionPrompt();
        }
    }

    protected virtual void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            HideInteractionPrompt();
            HideDialogueUI();
        }
    }

    protected virtual void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            OnInteract();
        }
    }

    protected abstract void OnInteract();

    protected void ShowInteractionPrompt()
    {
        // Логика отображения подсказки (например, через UI)
        Debug.Log(interactionPrompt);
    }

    protected void HideInteractionPrompt()
    {
        // Логика скрытия подсказки
        Debug.Log("Hiding prompt");
    }

    protected virtual void ShowDialogueUI()
    {
        // Логика отображения диалогового UI (может быть переопределена)
        Debug.Log("Showing dialogue UI");
    }

    protected virtual void HideDialogueUI()
    {
        // Логика скрытия диалогового UI (может быть переопределена)
        Debug.Log("Hiding dialogue UI");
    }
}