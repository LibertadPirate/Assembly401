using System;
using UnityEngine;

// Token: 0x020005B2 RID: 1458
[Serializable]
public class BTRBodySpring
{
	// Token: 0x06002FCF RID: 12239 RVA: 0x00331B78 File Offset: 0x0032FD78
	public virtual void Update(float deltaTime)
	{
		if (this.NeedUpdate)
		{
			this.Velocity += this.ForceAccumulatorLimitless * this.Intensity;
			this.ForceAccumulatorLimitless = Vector3.zero;
			this.NeedUpdate = false;
		}
		float d = this.ReturnSpeed * deltaTime;
		if (this.UseOffset)
		{
			this.Velocity -= (this.Current - this.Offset) * d;
		}
		else
		{
			this.Velocity -= this.Current * d;
		}
		this.Velocity *= this.Damping;
		this.Current += this.Velocity;
	}

	// Token: 0x06002FD0 RID: 12240 RVA: 0x00331C48 File Offset: 0x0032FE48
	public virtual void AddAccelerationLimitless(int comp, float val)
	{
		ref Vector3 ptr = ref this.ForceAccumulatorLimitless;
		ptr[comp] += val;
		this.NeedUpdate = true;
	}

	// Token: 0x06002FD1 RID: 12241 RVA: 0x00196469 File Offset: 0x00194669
	public virtual Vector3 GetValue(bool useOffset)
	{
		if (useOffset)
		{
			return this.Offset + this.Current;
		}
		return this.Current;
	}

	// Token: 0x040025AA RID: 9642
	public float ReturnSpeed;

	// Token: 0x040025AB RID: 9643
	public float Damping;

	// Token: 0x040025AC RID: 9644
	public float Intensity;

	// Token: 0x040025AD RID: 9645
	public bool UseOffset;

	// Token: 0x040025AE RID: 9646
	[HideInInspector]
	public Vector3 Offset;

	// Token: 0x040025AF RID: 9647
	[HideInInspector]
	public Vector3 Velocity;

	// Token: 0x040025B0 RID: 9648
	[HideInInspector]
	public Vector3 Current;

	// Token: 0x040025B1 RID: 9649
	[HideInInspector]
	public Vector3 ForceAccumulatorLimitless;

	// Token: 0x040025B2 RID: 9650
	[HideInInspector]
	public bool NeedUpdate;

	// Token: 0x040025B3 RID: 9651
	[HideInInspector]
	public bool StableOn;
}
