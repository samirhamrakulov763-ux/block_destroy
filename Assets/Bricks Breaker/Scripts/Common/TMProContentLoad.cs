using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Добавьте это

public class TMProContentLoad : MonoBehaviour
{
    void Start()
    {
        // Проверьте, может быть это статический метод из TMPro
        TMPro.TextMeshProUGUI textComponent = GetComponent<TextMeshProUGUI>();
        if (textComponent != null)
        {
            // Ваш код для работы с текстом
        }
    }
}