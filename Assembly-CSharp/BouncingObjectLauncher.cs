using System;
using UnityEngine;

// Token: 0x020005E2 RID: 1506
public class BouncingObjectLauncher : MonoBehaviour
{
	// Token: 0x0600311C RID: 12572 RVA: 0x001975C6 File Offset: 0x001957C6
	public void Launch()
	{
		this.method_0(base.transform);
	}

	// Token: 0x0600311D RID: 12573 RVA: 0x00335784 File Offset: 0x00333984
	public void method_0(Transform from)
	{
		if (this.gameObject_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.gameObject_0);
		}
		this.gameObject_0 = new GameObject("BouncingObject");
		this.gameObject_0.AddComponent<BouncingObject>().Init(from.position, from.forward * this._jumpSpeed, this._radius, this._playMult, this._castMask, this._maxCastCount, this._deltaTimeStep, this._randomReboundSpread, this._bounceSpeedMult, true);
	}

	// Token: 0x040026C0 RID: 9920
	[SerializeField]
	private LayerMask _castMask;

	// Token: 0x040026C1 RID: 9921
	[SerializeField]
	private int _maxCastCount;

	// Token: 0x040026C2 RID: 9922
	[SerializeField]
	private float _deltaTimeStep;

	// Token: 0x040026C3 RID: 9923
	[SerializeField]
	private float _jumpSpeed;

	// Token: 0x040026C4 RID: 9924
	[SerializeField]
	private float _playMult;

	// Token: 0x040026C5 RID: 9925
	[SerializeField]
	private float _randomReboundSpread;

	// Token: 0x040026C6 RID: 9926
	[SerializeField]
	private float _bounceSpeedMult;

	// Token: 0x040026C7 RID: 9927
	[SerializeField]
	private float _radius;

	// Token: 0x040026C8 RID: 9928
	private GameObject gameObject_0;
}
