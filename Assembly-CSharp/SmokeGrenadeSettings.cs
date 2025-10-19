using System;
using UnityEngine;

// Token: 0x02000616 RID: 1558
public class SmokeGrenadeSettings : GrenadeSettings
{
	// Token: 0x06003424 RID: 13348 RVA: 0x001995CD File Offset: 0x001977CD
	public void OnValidate()
	{
		if (this._emissionArea != null)
		{
			this._initialRadius = this._emissionArea.radius;
			this._pivot = this._emissionArea.transform.localPosition;
		}
	}

	// Token: 0x04002869 RID: 10345
	[SerializeField]
	public SphereCollider _emissionArea;

	// Token: 0x0400286A RID: 10346
	[SerializeField]
	public AnimationCurve _sizeOverTime;

	// Token: 0x0400286B RID: 10347
	[SerializeField]
	public float _initialRadius;

	// Token: 0x0400286C RID: 10348
	[SerializeField]
	public float _radiusMultiplier = 1f;

	// Token: 0x0400286D RID: 10349
	[SerializeField]
	public Vector3 _pivot;

	// Token: 0x0400286E RID: 10350
	[SerializeField]
	public Vector3 _torque;

	// Token: 0x0400286F RID: 10351
	[SerializeField]
	public float _torqueDelta = 0.3f;

	// Token: 0x04002870 RID: 10352
	[SerializeField]
	public float _areaStartPosNorm = 0.5f;
}
