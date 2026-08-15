using UnityEngine;

[ExecuteInEditMode]
public class KradSceneLightingControl : MonoBehaviour
{
	[ColorUsage(true, true)]
	public Color Sky;

	[ColorUsage(true, true)]
	public Color Equator;

	[ColorUsage(true, true)]
	public Color Ground;

	[ColorUsage(true, true)]
	public Color AmbientColor;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void Update()
	{
	}
}
