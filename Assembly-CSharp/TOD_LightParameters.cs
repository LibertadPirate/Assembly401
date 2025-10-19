using System;
using UnityEngine;

// Token: 0x020000B7 RID: 183
[Serializable]
public class TOD_LightParameters
{
	// Token: 0x040003C2 RID: 962
	[Tooltip("Refresh interval of the light source position in seconds.")]
	[GAttribute0(0f)]
	public float UpdateInterval;

	// Token: 0x040003C3 RID: 963
	[Tooltip("Controls how low the light source is allowed to go.\n = -1 light source can go as low as it wants.\n = 0 light source will never go below the horizon.\n = +1 light source will never leave zenith.")]
	[GAttribute2(-1f, 1f)]
	public float MinimumHeight;
}
