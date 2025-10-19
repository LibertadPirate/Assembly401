using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200082C RID: 2092
public class LightSwitcherOverkill : CameraLightSwitcher
{
	// Token: 0x06004416 RID: 17430 RVA: 0x0037B5EC File Offset: 0x003797EC
	public override void OnPreCull()
	{
		this.list_0.Clear();
		for (int i = 0; i < SceneLights.AllLights.Count; i++)
		{
			Light light = SceneLights.AllLights[i];
			if (light != null && light.enabled)
			{
				this.list_0.Add(light);
				light.enabled = false;
			}
		}
		base.OnPreCull();
	}

	// Token: 0x06004417 RID: 17431 RVA: 0x0037B650 File Offset: 0x00379850
	public override void OnPostRender()
	{
		foreach (Light light in this.list_0)
		{
			light.enabled = true;
		}
		base.OnPostRender();
	}

	// Token: 0x040037F0 RID: 14320
	private readonly List<Light> list_0 = new List<Light>();
}
