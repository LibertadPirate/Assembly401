using System;
using UnityEngine;

// Token: 0x020008BF RID: 2239
[RequireComponent(typeof(Light))]
public class MuzzleLight : MonoBehaviour
{
	// Token: 0x060048B1 RID: 18609 RVA: 0x0039B6A8 File Offset: 0x003998A8
	public void Start()
	{
		if (this.Lights == null || this.Lights.Length == 0)
		{
			this.Lights = new Light[1];
			this.Lights[0] = base.GetComponent<Light>();
			this.Lights[0].shadows = LightShadows.None;
		}
		Light[] lights = this.Lights;
		for (int i = 0; i < lights.Length; i++)
		{
			lights[i].color = new Color(1f, 0.65f, 0.45f);
		}
		this.SetIntensity(0f);
	}

	// Token: 0x060048B2 RID: 18610 RVA: 0x0039B72C File Offset: 0x0039992C
	public void SetIntensity(float intensity)
	{
		if (this.Lights != null && this.Lights.Length != 0)
		{
			bool enabled = intensity > 0.001f;
			foreach (Light light in this.Lights)
			{
				if (light)
				{
					light.intensity = intensity * 2f;
					light.enabled = enabled;
				}
			}
			return;
		}
	}

	// Token: 0x060048B3 RID: 18611 RVA: 0x0039B78C File Offset: 0x0039998C
	public void method_0()
	{
		float range = UnityEngine.Random.Range(this.Range.x, this.Range.y);
		Light[] lights = this.Lights;
		for (int i = 0; i < lights.Length; i++)
		{
			lights[i].range = range;
		}
	}

	// Token: 0x04003E40 RID: 15936
	[GAttribute6(0f, 10f, -1f)]
	public Vector2 Range = new Vector2(6f, 12f);

	// Token: 0x04003E41 RID: 15937
	public Light[] Lights;

	// Token: 0x04003E42 RID: 15938
	public AnimationCurve LightIntensityCurve = AnimationCurve.Linear(0f, 1f, 0.5f, 0f);
}
