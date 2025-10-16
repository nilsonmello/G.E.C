using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ConfirmationPopup : MenuScreen
{
    [Header("Confirmation Popup UI")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;
    public Button confirmButton;
    public Button cancelButton;
    private Action onConfirm;
    private Action onCancel;

    public void Setup(string title, string message, Action confirmAction, Action cancelAction = null)
    {
        titleText.text = title;
        messageText.text = message;

        onConfirm = confirmAction;
        onCancel = cancelAction;

        confirmButton.onClick.RemoveAllListeners();
        cancelButton.onClick.RemoveAllListeners();

        confirmButton.onClick.AddListener(() =>
        {
            onConfirm?.Invoke();
        });

        cancelButton.onClick.AddListener(() =>
        {
            onCancel?.Invoke();
        });
    }
}