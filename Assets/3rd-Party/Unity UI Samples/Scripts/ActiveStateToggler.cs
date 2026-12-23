using UnityEngine;


public class ActiveStateToggler : MonoBehaviour {

	public void ToggleActive ()
	{
		gameObject.SetActive (!gameObject.activeSelf);

    }	// ToggleActive ()


}	// class ActiveStateToggler
