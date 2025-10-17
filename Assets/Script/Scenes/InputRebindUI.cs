using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class InputRebindUI : MonoBehaviour
{
    [SerializeField] private TMP_Text moveUpText;
    [SerializeField] private TMP_Text moveDownText;
    [SerializeField] private TMP_Text moveLeftText;
    [SerializeField] private TMP_Text moveRightText;
    [SerializeField] private TMP_Text attackText;
    [SerializeField] private TMP_Text dashText;
    [SerializeField] private TMP_Text healText;
    [SerializeField] private TMP_Text areaStrikeText;
    [SerializeField] private TMP_Text rebindInstructionText;

    private PlayerInputActions inputActions;
    private TMP_Text currentRebindText;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        inputActions.Player.Enable();
        UpdateBindingDisplay();
    }

    public void RebindMoveUp()
    {
        StartRebind(inputActions.Player.Move, moveUpText, 1);
    }

    public void RebindMoveDown()
    {
        StartRebind(inputActions.Player.Move, moveDownText, 2);
    }

    public void RebindMoveLeft()
    {
        StartRebind(inputActions.Player.Move, moveLeftText, 3);
    }

    public void RebindMoveRight()
    {
        StartRebind(inputActions.Player.Move, moveRightText, 4);
    }

    public void RebindAttack()
    {
        RebindKey(inputActions.Player.Attack, attackText);
    }

    public void RebindDash()
    {
        RebindKey(inputActions.Player.Dash, dashText);
    }

    public void RebindHeal()
    {
        RebindKey(inputActions.Player.Heal, healText);
    }

    public void RebindAreaStrike()
    {
        RebindKey(inputActions.Player.AreaStrike, areaStrikeText);
    }

    private void StartRebind(InputAction action, TMP_Text displayText, int bindingIndex)
    {
        if (rebindInstructionText != null)
        {
            rebindInstructionText.text = "Нажмите новую клавишу, Esc для отмены...";
            rebindInstructionText.gameObject.SetActive(true);
        }
        currentRebindText = displayText;
        RebindKey(action, displayText, bindingIndex);
    }

    private void RebindKey(InputAction action, TMP_Text displayText, int bindingIndex = -1)
    {
        action.Disable();
        var rebindOperation = action.PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(operation =>
            {
                if (currentRebindText != null)
                {
                    currentRebindText.text = action.GetBindingDisplayString(bindingIndex);
                }
                if (rebindInstructionText != null)
                {
                    rebindInstructionText.gameObject.SetActive(false);
                }
                action.Enable();
                SaveAndReloadBindings();
                operation.Dispose();
            })
            .OnCancel(operation =>
            {
                if (rebindInstructionText != null)
                {
                    rebindInstructionText.gameObject.SetActive(false);
                }
                action.Enable();
                operation.Dispose();
            })
            .Start();
    }

    private void UpdateBindingDisplay()
    {
        moveUpText.text = inputActions.Player.Move.GetBindingDisplayString(1); // Up: W
        moveDownText.text = inputActions.Player.Move.GetBindingDisplayString(2); // Down: S
        moveLeftText.text = inputActions.Player.Move.GetBindingDisplayString(3); // Left: A
        moveRightText.text = inputActions.Player.Move.GetBindingDisplayString(4); // Right: D
        attackText.text = inputActions.Player.Attack.GetBindingDisplayString();
        dashText.text = inputActions.Player.Dash.GetBindingDisplayString();
        healText.text = inputActions.Player.Heal.GetBindingDisplayString();
        areaStrikeText.text = inputActions.Player.AreaStrike.GetBindingDisplayString();
    }

    private void SaveBindings()
    {
        PlayerPrefs.SetString("InputBindings", inputActions.SaveBindingOverridesAsJson());
        PlayerPrefs.Save();
    }

    private void SaveAndReloadBindings()
    {
        SaveBindings();
        if (Player.Instance != null)
        {
            Player.Instance.ReloadBindings();
        }
    }

    private void LoadBindings()
    {
        if (PlayerPrefs.HasKey("InputBindings"))
        {
            inputActions.LoadBindingOverridesFromJson(PlayerPrefs.GetString("InputBindings"));
            UpdateBindingDisplay();
        }
    }

    private void OnEnable()
    {
        LoadBindings();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }
}