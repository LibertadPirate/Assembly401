using System;
using UnityEngine;

// Token: 0x020005C6 RID: 1478
[Serializable]
public struct InitialPosition
{
	// Token: 0x06003064 RID: 12388 RVA: 0x003333B0 File Offset: 0x003315B0
	public InitialPosition(Transform t, Rigidbody r)
	{
		this.Transform = t;
		this.Positioin = this.Transform.localPosition;
		this.Rotation = this.Transform.localRotation;
		this.Rigidbody = r;
		this.IsKinematic = (r != null && r.isKinematic);
	}

	// Token: 0x06003065 RID: 12389 RVA: 0x00333408 File Offset: 0x00331608
	public void Reset()
	{
		this.Transform.localPosition = this.Positioin;
		this.Transform.localRotation = this.Rotation;
		if (this.Rigidbody == null)
		{
			return;
		}
		this.Rigidbody.isKinematic = this.IsKinematic;
		this.Rigidbody.Sleep();
	}

	// Token: 0x0400262A RID: 9770
	public Transform Transform;

	// Token: 0x0400262B RID: 9771
	public Rigidbody Rigidbody;

	// Token: 0x0400262C RID: 9772
	public Vector3 Positioin;

	// Token: 0x0400262D RID: 9773
	public Quaternion Rotation;

	// Token: 0x0400262E RID: 9774
	public bool IsKinematic;
}
