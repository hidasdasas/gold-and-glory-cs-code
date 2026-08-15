using UnityEngine;

namespace GarenaTA
{
	[ExecuteInEditMode]
	public class GlobalHeightFog : MonoBehaviour
	{
		[Header("高度雾")]
		[ColorUsage(true, true)]
		public Color FogColor;

		[Range(0.01f, 100f)]
		public float FogFalloff;

		[Range(-20f, 20f)]
		public float FogHeight;

		private int id_global_FogColor;

		private int id_global_FogParas;

		private void Start()
		{
		}

		private void SetGlobalHeightFog()
		{
		}
	}
}
