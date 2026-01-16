using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_LifeController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private Image _fillableLifeBar;
    [SerializeField] private Gradient _lifeBarGradient;

    public void UpdateLifeBar(int currentHp, int maxHp)
    {
        float lifePercentage = (float)currentHp / maxHp;

        _hpText.text = $"{currentHp} / {maxHp}";
        _fillableLifeBar.fillAmount = lifePercentage;
        _fillableLifeBar.color = _lifeBarGradient.Evaluate(lifePercentage);
    }
}
