using System;
using UnityEngine;
using UnityStandardAssets.Water;

// Token: 0x02000936 RID: 2358
[ExecuteInEditMode]
[RequireComponent(typeof(WaterBase))]
public class WaterController : MonoBehaviour
{
	// Token: 0x06004C67 RID: 19559 RVA: 0x003B1A50 File Offset: 0x003AFC50
	public void Update()
	{
		if (!this.waterBase_0)
		{
			this.waterBase_0 = (WaterBase)base.gameObject.GetComponent(typeof(WaterBase));
		}
		if (this.waterBase_0 == null)
		{
			return;
		}
		TOD_Sky instance = MonoBehaviourSingleton<TOD_Sky>.Instance;
		if (instance == null)
		{
			return;
		}
		Vector3 sunDirection = instance.SunDirection;
		Color sunLightColor = instance.SunLightColor;
		float b = Mathf.Clamp01(sunDirection.y * 4f);
		Material sharedMaterial = this.waterBase_0.sharedMaterial;
		if (sharedMaterial == null)
		{
			return;
		}
		Color value = sunLightColor * this.WaterColor * b;
		value.a = this.WaterColor.a;
		sharedMaterial.SetColor(WaterController.int_0, value);
		sharedMaterial.SetVector(WaterController.int_1, -sunDirection);
		sharedMaterial.SetColor(WaterController.int_2, this.SpecularColor * sunLightColor);
		sharedMaterial.SetFloat(WaterController.int_3, this.Shininess);
	}

	// Token: 0x040043BB RID: 17339
	public Color WaterColor;

	// Token: 0x040043BC RID: 17340
	public Color SpecularColor;

	// Token: 0x040043BD RID: 17341
	[Range(0f, 500f)]
	public float Shininess;

	// Token: 0x040043BE RID: 17342
	private WaterBase waterBase_0;

	// Token: 0x040043BF RID: 17343
	private static readonly int int_0 = Shader.PropertyToID("_BaseColor");

	// Token: 0x040043C0 RID: 17344
	private static readonly int int_1 = Shader.PropertyToID("_WorldLightDir");

	// Token: 0x040043C1 RID: 17345
	private static readonly int int_2 = Shader.PropertyToID("_SpecularColor");

	// Token: 0x040043C2 RID: 17346
	private static readonly int int_3 = Shader.PropertyToID("_Shininess");
}
