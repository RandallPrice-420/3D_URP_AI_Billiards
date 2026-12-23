using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(Image))]
public class ScrollDetailTexture : MonoBehaviour
{
	public bool    uniqueMaterial  = false;
	public Vector2 scrollPerSecond = Vector2.zero;



	private Material  _copy;
	private Matrix4x4 _matrix;
	private Material  _original;
	private Image     _sprite;

	private readonly Material _material;



    private void OnDisable ()
	{
		if (_copy != null)
		{
			_sprite.material = _original;

			if (Application.isEditor)
			{
				UnityEngine.Object.DestroyImmediate(_copy);
			}
			else
			{
				UnityEngine.Object.Destroy(_copy);
			}

			_copy = null;
		}

		_original = null;

    }   // OnDisable ()


	private void OnEnable ()
	{
		_sprite   = GetComponent<Image>();
		_original = _sprite.material;

		if (uniqueMaterial && _sprite.material != null)
		{
            _copy = new Material(_original)
            {
                name      = "Copy of " + _original.name,
                hideFlags = HideFlags.DontSave
            };
            _sprite.material = _copy;
		}

	}	// OnEnable()


    private void Update ()
	{
		Material mat = (_copy != null) ? _copy : _original;

		if (mat != null)
		{
			Texture tex = mat.GetTexture("_DetailTex");

			if (tex != null)
			{
				mat.SetTextureOffset("_DetailTex", scrollPerSecond * Time.time);

				// TODO: It would be better to add support for MaterialBlocks on UIRenderer,
				// because currently only one Update() function's matrix can be active at a time.
				// With material block properties, the batching would be correctly broken up instead,
				// and would work with multiple widgets using this detail shader.
			}
		}

	}	// Update()


}	// class ScrollDetailTexture
