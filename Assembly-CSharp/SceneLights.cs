using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020007B3 RID: 1971
public class SceneLights : MonoBehaviour
{
	// Token: 0x060041CC RID: 16844 RVA: 0x00373F2C File Offset: 0x0037212C
	public void Awake()
	{
		if (Application.isPlaying)
		{
			foreach (Light light in this._lights)
			{
				if (light != null)
				{
					SceneLights.AllLights.Add(light);
				}
			}
		}
	}

	// Token: 0x060041CD RID: 16845 RVA: 0x001A3598 File Offset: 0x001A1798
	public void RecacheLights()
	{
		this._lights = GClass870.FindUnityObjectsOfType<Light>().Where(new Func<Light, bool>(this.method_0)).ToArray<Light>();
	}

	// Token: 0x060041D0 RID: 16848 RVA: 0x001A35CF File Offset: 0x001A17CF
	[CompilerGenerated]
	public bool method_0(Light x)
	{
		return x.gameObject.scene == base.gameObject.scene;
	}

	// Token: 0x0400354C RID: 13644
	public static List<Light> AllLights = new List<Light>();

	// Token: 0x0400354D RID: 13645
	[SerializeField]
	private Light[] _lights;
}
