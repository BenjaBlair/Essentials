using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Slider))]
public class sliderHealth : MonoBehaviour
{
    public ScriptableObject dataObj;

    private Slider sliderObj;

    private void Awake()
    {
        sliderObj = GetComponent<Slider>();
    }

    public void UpdateWithFloatData()
    {
        float newValue;

        if (dataObj is SimpleFloatData simpleData)
        {
            newValue = simpleData.value;

            if (newValue < 1e-5f || Mathf.Approximately(newValue, 0f))
            {
                simpleData.value = 0f;
                newValue = 0f;
            }
        }
        else if (dataObj is FloatData floatData)
        {
            newValue = floatData.Value;

            if (newValue < 1e-5f || Mathf.Approximately(newValue, 0f))
            {
                floatData.Value = 0f;
                newValue = 0f;
            }
        }
        else
        {
            Debug.LogWarning(
                "Data Obj must be either SimpleFloatData or FloatData.",
                this
            );
            return;
        }

        sliderObj.value = newValue;

        if (newValue < 1e-5f || Mathf.Approximately(newValue, 0f)) // prevents rounding errors
        {
            newValue = 0f;
            sliderObj.value = newValue;
            Debug.LogWarning("YOU DIED");
            GameManager.Instance.GameOver();
        }
    }
}
