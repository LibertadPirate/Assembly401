using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace CW2.Animations
{
	// Token: 0x020009ED RID: 2541
	[Serializable]
	public class SmoothRandom
	{
		// Token: 0x060052DE RID: 21214 RVA: 0x003D66D4 File Offset: 0x003D48D4
		public float GetValue(float deltaTime)
		{
			this.CountDown -= deltaTime;
			if (this.CountDown < 0f)
			{
				float num = UnityEngine.Random.Range(this.MinMaxDelay.x, this.MinMaxDelay.y);
				this.CountDown = num;
				float num2 = (UnityEngine.Random.Range(-this.Amplitude, this.Amplitude) - this.CurrentVal) / num;
				this.Increase += (num2 - this.Increase) * this.Hardness;
			}
			this.CurrentVal += this.Increase * deltaTime;
			return this.CurrentVal;
		}

		// Token: 0x0400496A RID: 18794
		[FormerlySerializedAs("Amlitude")]
		[Range(0f, 5f)]
		public float Amplitude = 0.1f;

		// Token: 0x0400496B RID: 18795
		[GAttribute6(0f, 1f, -1f)]
		public Vector2 MinMaxDelay = new Vector2(0.3f, 0.6f);

		// Token: 0x0400496C RID: 18796
		[Range(0f, 2f)]
		public float Hardness = 0.1f;

		// Token: 0x0400496D RID: 18797
		[NonSerialized]
		public float CountDown;

		// Token: 0x0400496E RID: 18798
		[NonSerialized]
		public float CurrentVal;

		// Token: 0x0400496F RID: 18799
		[NonSerialized]
		public float Increase;
	}
}
