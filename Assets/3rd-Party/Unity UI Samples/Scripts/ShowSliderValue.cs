using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(Text))]
public class ShowSliderValue : MonoBehaviour
{
	public void UpdateLabel (float value)
	{
		Text label = GetComponent<Text>();

		if (label != null)
		{
			label.text = Mathf.RoundToInt(value * 100) + "%";
		}

    }	// UpdateLabel()


}	// class ShowSliderValue
