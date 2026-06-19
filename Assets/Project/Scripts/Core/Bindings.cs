
	// private const string RebindsPreferenceKey = "InputKeyBindings";
		// LoadKeyBindings();


	// private void LoadKeyBindings()
	// {
	// 	if (PlayerPrefs.HasKey(RebindsPreferenceKey))
	// 	{
	// 		string rebinds = PlayerPrefs.GetString(RebindsPreferenceKey);
	// 		_controls.asset.LoadBindingOverridesFromJson(rebinds);
	// 	}
	// }



// public string GetBindingDisplayString(string actionName)
    // {
    //     InputAction action = _controls.asset.FindAction($"Player/{actionName}");
    //     return action != null ? action.GetBindingDisplayString() : string.Empty;
    // }

    // private void SaveBindings()
    // {
    //     string rebinds = _controls.asset.SaveBindingOverridesAsJson();
    //     PlayerPrefs.SetString(RebindsPreferenceKey, rebinds);
    //     PlayerPrefs.Save();
    // }

	/// <summary>
    /// Метод для переназначения ОДИНОЧНОЙ кнопки (например, Jump)
    /// </summary>
    // public void StartRebindingForAction(string actionName, Action onComplete)
    // {
    //     // Находим нужный экшен в карте Player по имени строки безопасным путем
    //     InputAction action = _controls.asset.FindAction($"Player/{actionName}");
        
    //     if (action == null)
    //     {
    //         Debug.LogError($"Экшен {actionName} не найден!");
    //         return;
    //     }

    //     // Временно выключаем ввод, чтобы игрок случайно не нажал что-то во время настройки
    //     _controls.Player.Disable();

    //     // Запускаем встроенную операцию ребиндинга
    //     var rebindOperation = action.PerformInteractiveRebinding()
    //         // Исключаем системные кнопки, чтобы случайно не забиндить на них игру
    //         .WithControlsExcluding("Mouse/position") 
    //         .WithControlsExcluding("Mouse/delta")
    //         .WithCancelingThrough("<Keyboard>/escape") // Отмена на Escape
    //         .OnComplete(operation =>
    //         {
    //             // Когда игрок нажал новую кнопку:
    //             operation.Dispose();      // Освобождаем память операции
    //             SaveBindings();           // Сохраняем новые настройки в PlayerPrefs
    //             _controls.Player.Enable(); // Включаем управление обратно
    //             onComplete?.Invoke();     // Вызываем колбэк для обновления UI
    //         })
    //         .OnCancel(operation =>
    //         {
    //             // Если игрок нажал Escape (отмена):
    //             operation.Dispose();
    //             _controls.Player.Enable();
    //             onComplete?.Invoke();
    //         });

    //     rebindOperation.Start();
    // }




	// using UnityEngine;
// using UnityEngine.UI;
// using TMPro; // Используем TextMeshPro для текста

// public class RebindButtonSlot : MonoBehaviour
// {
//     [Header("Настройки Экшена")]
//     [Tooltip("Имя экшена в Input Actions ассете (например: Jump, ChangeGravity)")]
//     [SerializeField] private string targetActionName;

//     [Header("UI Элементы")]
//     [SerializeField] private Button rebindButton;
//     [SerializeField] private TextMeshProUGUI bindingDisplayNameText;

//     private void Start()
//     {
//         // При старте выводим текущую клавишу (например, "Space")
//         UpdateUI();

//         // Вешаем метод на клик по кнопке
//         rebindButton.onClick.AddListener(DoRebind);
//     }

//     private void DoRebind()
//     {
//         // Меняем текст, показывая игроку, что игра ждет нажатия кнопки
//         bindingDisplayNameText.text = "Нажмите клавишу...";
//         rebindButton.interactable = false; // Отключаем кнопку на время ожидания

//         // Запускаем ребинд через наш синглтон
//         InputHandler.Instance.StartRebindingForAction(targetActionName, () =>
//         {
//             // Этот блок кода (колбэк) выполнится, когда игрок нажмет новую кнопку или отменит ввод
//             UpdateUI();
//             rebindButton.interactable = true;
//         });
//     }

//     private void UpdateUI()
//     {
//         if (InputHandler.Instance != null)
//         {
//             // Берем актуальное название кнопки из Input System
//             bindingDisplayNameText.text = InputHandler.Instance.GetBindingDisplayString(targetActionName);
//         }
//     }
// }

// Как это настроить в Unity Editor:В Canvas создай UI-кнопку.Внутри кнопки создай текстовое поле (TextMeshPro) для отображения названия клавиши.Добавь на этот объект скрипт RebindButtonSlot.Перетащи саму кнопку и текст в соответствующие слоты скрипта в инспекторе.В поле Target Action Name напиши точное имя экшена из твоего ассета (например, Jump или ChangeGravity).
