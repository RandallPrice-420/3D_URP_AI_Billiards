using UnityEngine;
using UnityEngine.EventSystems;


[RequireComponent(typeof(Renderer)), RequireComponent(typeof(Light))]
public class ChangeColor : MonoBehaviour, IPointerClickHandler
{
	public void OnPointerClick(PointerEventData data)
	{
		if (GetComponent<Renderer>() != null)
		{
			GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value, 1.0f);
		}
		else if (GetComponent<Light>() != null)
		{
			GetComponent<Light>().color = new Color(Random.value, Random.value, Random.value, 1.0f);
		}

	}   // OnPointerClick()


	public void OnValueChanged(float value, int channel)
	{
		Color c = Color.white;

		if (GetComponent<Renderer>() != null)
		{
			c = GetComponent<Renderer>().material.color;
		}
		else if (GetComponent<Light>() != null)
		{
			c = GetComponent<Light>().color;
		}

		c[channel] = value;

		if (GetComponent<Renderer>() != null)
		{
			GetComponent<Renderer>().material.color = c;
		}
		else if (GetComponent<Light>() != null)
		{
			GetComponent<Light>().color = c;
		}
	}   // OnValueChanged()


	public void SetBlue(float value)
	{
		OnValueChanged(value, 2);

	}   // SetBlue()


	public void SetGreen(float value)
	{
		OnValueChanged(value, 1);

	}   // SetGreen()


	public void SetRed(float value)
	{
		OnValueChanged(value, 0);

	}   // SetRed()


}	// class ChangeColor
