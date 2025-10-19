using System;
using UnityEngine;

namespace EFT.HealthSystem
{
	// Token: 0x02001875 RID: 6261
	public class HealthValue
	{
		// Token: 0x17001F42 RID: 8002
		// (get) Token: 0x0600C40B RID: 50187 RVA: 0x001F94D2 File Offset: 0x001F76D2
		// (set) Token: 0x0600C40C RID: 50188 RVA: 0x00548DA4 File Offset: 0x00546FA4
		public virtual float Current
		{
			get
			{
				return this.Value.Current;
			}
			set
			{
				float num = value;
				float current = this.Value.Current;
				float num2 = num - current;
				if (num2 < 0f)
				{
					num = current + num2 * this.DownMult;
				}
				this.Value.Current = Mathf.Clamp(num, this.Value.Minimum, this.Value.Maximum);
				this.LastDiff = this.Value.Current - current;
			}
		}

		// Token: 0x17001F43 RID: 8003
		// (get) Token: 0x0600C40D RID: 50189 RVA: 0x001F94DF File Offset: 0x001F76DF
		public float Minimum
		{
			get
			{
				return this.Value.Minimum;
			}
		}

		// Token: 0x17001F44 RID: 8004
		// (get) Token: 0x0600C40E RID: 50190 RVA: 0x001F94EC File Offset: 0x001F76EC
		public float Maximum
		{
			get
			{
				return this.Value.Maximum;
			}
		}

		// Token: 0x17001F45 RID: 8005
		// (get) Token: 0x0600C40F RID: 50191 RVA: 0x001F94F9 File Offset: 0x001F76F9
		public ValueStruct CurrentAndMaximum
		{
			get
			{
				return this.Value;
			}
		}

		// Token: 0x17001F46 RID: 8006
		// (get) Token: 0x0600C410 RID: 50192 RVA: 0x001F9501 File Offset: 0x001F7701
		public float Normalized
		{
			get
			{
				return this.Value.Normalized;
			}
		}

		// Token: 0x17001F47 RID: 8007
		// (get) Token: 0x0600C411 RID: 50193 RVA: 0x001F950E File Offset: 0x001F770E
		// (set) Token: 0x0600C412 RID: 50194 RVA: 0x001F9516 File Offset: 0x001F7716
		public float LastDiff { get; set; }

		// Token: 0x17001F48 RID: 8008
		// (get) Token: 0x0600C413 RID: 50195 RVA: 0x001F951F File Offset: 0x001F771F
		// (set) Token: 0x0600C414 RID: 50196 RVA: 0x001F9527 File Offset: 0x001F7727
		public float DownMult { get; set; }

		// Token: 0x17001F49 RID: 8009
		// (get) Token: 0x0600C415 RID: 50197 RVA: 0x001F9530 File Offset: 0x001F7730
		public bool AtMinimum
		{
			get
			{
				return this.Value.AtMinimum;
			}
		}

		// Token: 0x17001F4A RID: 8010
		// (get) Token: 0x0600C416 RID: 50198 RVA: 0x001F953D File Offset: 0x001F773D
		public bool AtMaximum
		{
			get
			{
				return this.Value.AtMaximum;
			}
		}

		// Token: 0x0600C417 RID: 50199 RVA: 0x001F954A File Offset: 0x001F774A
		public HealthValue(Profile.ProfileHealthClass.ValueInfo valueInfo)
		{
			this.method_0(valueInfo.Current, valueInfo.Minimum, valueInfo.Maximum);
		}

		// Token: 0x0600C418 RID: 50200 RVA: 0x001F956A File Offset: 0x001F776A
		public HealthValue(float cur, float max, float min = 0f)
		{
			this.method_0(cur, min, max);
		}

		// Token: 0x0600C419 RID: 50201 RVA: 0x001F957B File Offset: 0x001F777B
		public void method_0(float cur, float min, float max)
		{
			this.Value.Minimum = min;
			this.Value.Maximum = max;
			this.Value.Current = cur;
			this.DownMult = 1f;
		}

		// Token: 0x04009AD1 RID: 39633
		[NonSerialized]
		public ValueStruct Value;
	}
}
