using System;
using UnityEngine;

// Token: 0x020006E4 RID: 1764
public class FlickeringLights : MonoBehaviour
{
	// Token: 0x06003A3F RID: 14911 RVA: 0x0019E113 File Offset: 0x0019C313
	public void Start()
	{
		this.float_0 = UnityEngine.Random.Range(0f, 100f);
		this.light_0 = base.GetComponent<Light>();
	}

	// Token: 0x06003A40 RID: 14912 RVA: 0x00352F4C File Offset: 0x0035114C
	public void Update()
	{
		float t = Mathf.PerlinNoise(this.float_0, Time.time * this.FlickerRate);
		if (this.light_0 != null)
		{
			this.light_0.intensity = Mathf.Lerp(this.MinIntensity, this.MaxIntensity, t);
		}
	}

	// Token: 0x04002E96 RID: 11926
	public float MinIntensity = 0.8f;

	// Token: 0x04002E97 RID: 11927
	public float MaxIntensity = 1.2f;

	// Token: 0x04002E98 RID: 11928
	public float FlickerRate = 5f;

	// Token: 0x04002E99 RID: 11929
	private float float_0;

	// Token: 0x04002E9A RID: 11930
	private Light light_0;
}
