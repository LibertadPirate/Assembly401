using System;

namespace EFT.HealthSystem
{
	// Token: 0x02001873 RID: 6259
	public struct ValueStruct
	{
		// Token: 0x17001F3E RID: 7998
		// (get) Token: 0x0600C404 RID: 50180 RVA: 0x001F9452 File Offset: 0x001F7652
		public float Normalized
		{
			get
			{
				return this.Current / this.Maximum;
			}
		}

		// Token: 0x17001F3F RID: 7999
		// (get) Token: 0x0600C405 RID: 50181 RVA: 0x001F9461 File Offset: 0x001F7661
		public bool AtMinimum
		{
			get
			{
				return !(this.Current - this.Minimum).Positive();
			}
		}

		// Token: 0x17001F40 RID: 8000
		// (get) Token: 0x0600C406 RID: 50182 RVA: 0x001F9478 File Offset: 0x001F7678
		public bool AtMaximum
		{
			get
			{
				return !(this.Maximum - this.Current).Positive();
			}
		}

		// Token: 0x04009ACA RID: 39626
		public float Current;

		// Token: 0x04009ACB RID: 39627
		public float Maximum;

		// Token: 0x04009ACC RID: 39628
		public float Minimum;

		// Token: 0x04009ACD RID: 39629
		public float OverDamageReceivedMultiplier;

		// Token: 0x04009ACE RID: 39630
		public float EnvironmentDamageMultiplier;
	}
}
