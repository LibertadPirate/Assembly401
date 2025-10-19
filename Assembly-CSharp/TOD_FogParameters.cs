using System;
using UnityEngine;

// Token: 0x020000B8 RID: 184
[Serializable]
public class TOD_FogParameters
{
	// Token: 0x040003C4 RID: 964
	[Tooltip("Fog color mode.")]
	public TOD_FogType Mode = TOD_FogType.Color;

	// Token: 0x040003C5 RID: 965
	[Tooltip("Fog color sampling height.\n = 0 fog is atmosphere color at horizon.\n = 1 fog is atmosphere color at zenith.")]
	[GAttribute2(0f, 1f)]
	public float HeightBias;
}
