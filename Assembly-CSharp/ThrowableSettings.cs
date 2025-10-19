using System;
using UnityEngine;

// Token: 0x02000618 RID: 1560
public class ThrowableSettings : MonoBehaviour
{
	// Token: 0x04002871 RID: 10353
	[SerializeField]
	public Vector3 Offset;

	// Token: 0x04002872 RID: 10354
	[SerializeField]
	[Header("Threshold sqrMagnitude")]
	public float VelocityTreshold = 0.005f;
}
