using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016D7 RID: 5847
	[Serializable]
	public class RecoilProcessBase
	{
		// Token: 0x0600B7CE RID: 47054 RVA: 0x005257D8 File Offset: 0x005239D8
		public virtual void CalculateRecoil(float deltaTime)
		{
			if (this.NeedUpdate)
			{
				this.Velocity += this.ForceAccumulatorLimitless * this.Intensity;
				this.ForceAccumulatorLimitless = Vector3.zero;
				this.NeedUpdate = false;
			}
			float returnSpeed = this.ReturnSpeed;
			if (this.UseOffset)
			{
				this.Velocity -= (this.Current - this.Offset) * returnSpeed;
			}
			else
			{
				this.Velocity -= this.Current * returnSpeed;
			}
			this.Velocity *= this.Damping;
			this.Current += this.Velocity;
		}

		// Token: 0x0600B7CF RID: 47055 RVA: 0x005258A8 File Offset: 0x00523AA8
		public virtual void AddAccelerationLimitless(int comp, float val)
		{
			ref Vector3 ptr = ref this.ForceAccumulatorLimitless;
			ptr[comp] += val;
			this.NeedUpdate = true;
		}

		// Token: 0x0600B7D0 RID: 47056 RVA: 0x001F0E56 File Offset: 0x001EF056
		public virtual Vector3 GetRecoil(bool useOffset)
		{
			if (useOffset)
			{
				return this.Offset + this.Current;
			}
			return this.Current;
		}

		// Token: 0x04009375 RID: 37749
		[Tooltip("Скорость возврата к исходному положению")]
		public float ReturnSpeed;

		// Token: 0x04009376 RID: 37750
		[Tooltip("Раскачивание")]
		public float Damping;

		// Token: 0x04009377 RID: 37751
		[Tooltip("Сила отдачи")]
		public float Intensity;

		// Token: 0x04009378 RID: 37752
		[Tooltip("Применение смещения извне, например эффект дыхния")]
		public bool UseOffset;

		// Token: 0x04009379 RID: 37753
		[HideInInspector]
		public Vector3 Offset;

		// Token: 0x0400937A RID: 37754
		[HideInInspector]
		public Vector3 Velocity;

		// Token: 0x0400937B RID: 37755
		[HideInInspector]
		public Vector3 Current;

		// Token: 0x0400937C RID: 37756
		[HideInInspector]
		public Vector3 ForceAccumulatorLimitless;

		// Token: 0x0400937D RID: 37757
		[HideInInspector]
		public bool NeedUpdate;

		// Token: 0x0400937E RID: 37758
		[HideInInspector]
		public bool StableOn;
	}
}
