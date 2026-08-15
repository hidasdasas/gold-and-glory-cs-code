using UnityEngine;

public class FlickerLight : MonoBehaviour
{
	[SerializeField]
	private Material linkMaterial;

	private float initialValue;

	private Vector3 initialPosition;

	private Vector3 initialScale;

	private float initialTime;

	private Light lightRef;

	public float amount;

	public float speed;

	public bool adjustLocation;

	public float locationAdjustAmount;

	public bool adjustScale;

	public float scaleAdjustAmount;

	public Transform scaleObject;

	private int script_Flicker_ID;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
