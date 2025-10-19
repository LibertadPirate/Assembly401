using System;
using UnityEngine;

// Token: 0x020000B6 RID: 182
[Serializable]
public class TOD_StarParameters
{
	// Token: 0x040003BF RID: 959
	[Tooltip("Tiling of the stars texture.")]
	[GAttribute0(0f)]
	public float Tiling = 6f;

	// Token: 0x040003C0 RID: 960
	[Tooltip("Brightness of the stars.")]
	[GAttribute0(0f)]
	public float Brightness = 3f;

	// Token: 0x040003C1 RID: 961
	[Tooltip("Type of the stars position calculation.")]
	public TOD_StarsPositionType Position = TOD_StarsPositionType.Rotating;
}
