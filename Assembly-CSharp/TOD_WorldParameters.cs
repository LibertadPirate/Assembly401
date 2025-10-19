using System;
using UnityEngine;

// Token: 0x020000B0 RID: 176
[Serializable]
public class TOD_WorldParameters
{
	// Token: 0x04000396 RID: 918
	[Tooltip("Latitude of the current location in degrees.")]
	[Range(-90f, 90f)]
	public float Latitude;

	// Token: 0x04000397 RID: 919
	[Tooltip("Longitude of the current location in degrees.")]
	[Range(-180f, 180f)]
	public float Longitude;

	// Token: 0x04000398 RID: 920
	[Tooltip("UTC/GMT time zone of the current location in hours.")]
	[Range(-14f, 14f)]
	public float UTC;
}
