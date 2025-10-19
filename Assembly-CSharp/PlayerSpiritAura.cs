using System;
using UnityEngine;

// Token: 0x02000649 RID: 1609
public class PlayerSpiritAura : MonoBehaviour
{
	// Token: 0x06003660 RID: 13920 RVA: 0x0019AE71 File Offset: 0x00199071
	public void UpdateBounds(Bounds localBounds)
	{
		localBounds.Expand(this._boundsExpand);
		this._collider.center = localBounds.center;
		this._collider.size = localBounds.size;
	}

	// Token: 0x06003661 RID: 13921 RVA: 0x0019AEA4 File Offset: 0x001990A4
	public Collider GetCollider()
	{
		return this._collider;
	}

	// Token: 0x04002AF7 RID: 10999
	[SerializeField]
	private BoxCollider _collider;

	// Token: 0x04002AF8 RID: 11000
	[SerializeField]
	private float _boundsExpand = 0.3f;
}
