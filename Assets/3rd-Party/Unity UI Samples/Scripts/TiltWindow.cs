using UnityEngine;


public class TiltWindow : MonoBehaviour
{
	public Vector2 range = new(5f, 3f);



	private Transform  _transform;
	private Quaternion _start;
	private Vector2    _rotation = Vector2.zero;



	private void Start ()
	{
		_transform = transform;
		_start = _transform.localRotation;

    }	// Start ()


    private void Update ()
	{
		Vector3 pos          = Input.mousePosition;
		float   halfWidth    = Screen.width  * 0.5f;
		float   halfHeight   = Screen.height * 0.5f;
		float   x            = Mathf.Clamp((pos.x - halfWidth ) / halfWidth,  -1f, 1f);
		float   y            = Mathf.Clamp((pos.y - halfHeight) / halfHeight, -1f, 1f);
		_rotation            = Vector2.Lerp(_rotation, new Vector2(x, y), Time.deltaTime * 5f);

		_transform.localRotation = _start * Quaternion.Euler(-_rotation.y * range.y,
			                                                  _rotation.x * range.x,
															  0f);
    }	//  Update ()


}	// class TiltWindow
