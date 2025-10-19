using System;
using UnityEngine;

// Token: 0x020000B9 RID: 185
[Serializable]
public class TOD_AmbientParameters
{
	// Token: 0x040003C6 RID: 966
	[Tooltip("Ambient light mode.")]
	public TOD_AmbientType Mode = TOD_AmbientType.Color;

	// Token: 0x040003C7 RID: 967
	[Tooltip("Refresh interval of the ambient light probe in seconds.")]
	[GAttribute0(0f)]
	public float UpdateInterval = 1f;
}
