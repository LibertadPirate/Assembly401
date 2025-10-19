using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016D6 RID: 5846
	[Serializable]
	public class OldRotationRecoilProcess : RotationRecoilProcessBase
	{
		// Token: 0x0600B7CA RID: 47050 RVA: 0x00525618 File Offset: 0x00523818
		public override void CalculateRecoil(float deltaTime)
		{
			if (this.NeedUpdate)
			{
				this.Velocity += this.ForceAccumulatorLimitless * this.Intensity;
				this.ForceAccumulatorLimitless = Vector3.zero;
				this.NeedUpdate = false;
				this.CurveTime = Mathf.Min(this.Current.sqrMagnitude, this.CurveTime);
			}
			this.CurveTime += deltaTime;
			this.Velocity *= this.Damping;
			this.Velocity -= this.Current * (this.ReturnSpeedCurve.Evaluate(this.CurveTime) * this.ReturnSpeed);
			this.Current += this.Velocity;
		}

		// Token: 0x0600B7CB RID: 47051 RVA: 0x005256F0 File Offset: 0x005238F0
		public void SaveOriginalReturnSpeedCurveValues()
		{
			if (this.OriginalReturnCurveValues != null)
			{
				return;
			}
			this.OriginalReturnCurveValues = new float[this.ReturnSpeedCurve.length];
			float value = this.ReturnSpeedCurve[0].value;
			for (int i = 0; i < this.ReturnSpeedCurve.length; i++)
			{
				this.OriginalReturnCurveValues[i] = this.ReturnSpeedCurve[i].value - value;
			}
		}

		// Token: 0x0600B7CC RID: 47052 RVA: 0x00525768 File Offset: 0x00523968
		public void SetReturnSpeedCurveScale(float mult)
		{
			float value = this.ReturnSpeedCurve[0].value;
			for (int i = 1; i < this.OriginalReturnCurveValues.Length; i++)
			{
				Keyframe key = this.ReturnSpeedCurve[i];
				key.value = value + this.OriginalReturnCurveValues[i] * mult;
				this.ReturnSpeedCurve.RemoveKey(i);
				this.ReturnSpeedCurve.AddKey(key);
			}
		}

		// Token: 0x04009372 RID: 37746
		public AnimationCurve ReturnSpeedCurve;

		// Token: 0x04009373 RID: 37747
		[NonSerialized]
		public float[] OriginalReturnCurveValues;

		// Token: 0x04009374 RID: 37748
		[NonSerialized]
		public float CurveTime;
	}
}
