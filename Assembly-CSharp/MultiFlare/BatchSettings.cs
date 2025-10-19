using System;
using UnityEngine;

namespace MultiFlare
{
	// Token: 0x020009A1 RID: 2465
	[Serializable]
	public class BatchSettings
	{
		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x060050C8 RID: 20680 RVA: 0x001ADC67 File Offset: 0x001ABE67
		public int Capacity
		{
			get
			{
				return this._capacity;
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x060050C9 RID: 20681 RVA: 0x001ADC6F File Offset: 0x001ABE6F
		public Material Material
		{
			get
			{
				return this._material;
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x060050CA RID: 20682 RVA: 0x001ADC77 File Offset: 0x001ABE77
		public float AlphaMultiplier
		{
			get
			{
				if (!this.IsNvEnabled)
				{
					return this.AlphaMultiplier_1;
				}
				return 1f;
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x060050CB RID: 20683 RVA: 0x001ADC8D File Offset: 0x001ABE8D
		public float SizeMultiplier
		{
			get
			{
				if (!this.IsNvEnabled)
				{
					return this.SizeMultiplier_1;
				}
				return 1f;
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x060050CC RID: 20684 RVA: 0x001ADCA3 File Offset: 0x001ABEA3
		// (set) Token: 0x060050CD RID: 20685 RVA: 0x001ADCAB File Offset: 0x001ABEAB
		public bool IsNvEnabled { get; set; }

		// Token: 0x060050CE RID: 20686 RVA: 0x001ADCB4 File Offset: 0x001ABEB4
		public void SetBlindnessProtectionFactor(float value)
		{
			value = Mathf.Clamp01(value);
			this.AlphaMultiplier_1 = 1f - this._blindProtectionAlphaFactor * value;
			this.SizeMultiplier_1 = 1f - this._blindProtectionSizeFactor * value;
		}

		// Token: 0x04004789 RID: 18313
		[NonSerialized]
		public float AlphaMultiplier_1 = 1f;

		// Token: 0x0400478A RID: 18314
		[NonSerialized]
		public float SizeMultiplier_1 = 1f;

		// Token: 0x0400478B RID: 18315
		[SerializeField]
		public int _capacity = 300;

		// Token: 0x0400478C RID: 18316
		[SerializeField]
		public Material _material;

		// Token: 0x0400478D RID: 18317
		[SerializeField]
		[Range(0f, 1f)]
		public float _blindProtectionAlphaFactor = 1f;

		// Token: 0x0400478E RID: 18318
		[SerializeField]
		[Range(0f, 1f)]
		public float _blindProtectionSizeFactor = 1f;
	}
}
