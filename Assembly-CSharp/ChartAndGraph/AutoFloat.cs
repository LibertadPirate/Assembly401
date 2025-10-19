using System;

namespace ChartAndGraph
{
	// Token: 0x02000ECF RID: 3791
	[Serializable]
	public struct AutoFloat
	{
		// Token: 0x060074F4 RID: 29940 RVA: 0x001C6538 File Offset: 0x001C4738
		public AutoFloat(bool automatic, float value)
		{
			this.Automatic = automatic;
			this.Value = value;
		}

		// Token: 0x060074F5 RID: 29941 RVA: 0x00454BF4 File Offset: 0x00452DF4
		public override bool Equals(object obj)
		{
			if (obj is AutoFloat)
			{
				AutoFloat autoFloat = (AutoFloat)obj;
				return (autoFloat.Automatic && this.Automatic) || (!autoFloat.Automatic && !this.Automatic && autoFloat.Value == this.Value);
			}
			return false;
		}

		// Token: 0x060074F6 RID: 29942 RVA: 0x001C6548 File Offset: 0x001C4748
		public override int GetHashCode()
		{
			if (this.Automatic)
			{
				return this.Automatic.GetHashCode();
			}
			return this.Value.GetHashCode();
		}

		// Token: 0x0400647C RID: 25724
		public bool Automatic;

		// Token: 0x0400647D RID: 25725
		public float Value;
	}
}
