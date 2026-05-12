using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHolder : MonoBehaviour
{
    [field: SerializeField] public TextMeshProUGUI DebugPanel { get; private set; }
    [field: SerializeField] public Button Sub2Button { get; private set; }
    [field: SerializeField] public Button UnSub2Button { get; private set; }
}
