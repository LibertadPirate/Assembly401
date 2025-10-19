using System;
using System.Globalization;

namespace EFT.Rendering.Clouds
{
	// Token: 0x02001305 RID: 4869
	[Serializable]
	public struct WindOrientation
	{
		// Token: 0x06009C93 RID: 40083 RVA: 0x004D6F80 File Offset: 0x004D5180
		public override string ToString()
		{
			if (this.mode == WindOrientation.WindOverrideMode.Global)
			{
				return this.mode.ToString();
			}
			string str = null;
			if (this.mode == WindOrientation.WindOverrideMode.Custom)
			{
				str = this.customValue.ToString(CultureInfo.InvariantCulture);
			}
			if (this.mode == WindOrientation.WindOverrideMode.Additive)
			{
				str = this.additiveValue.ToString(CultureInfo.InvariantCulture);
			}
			if (this.mode == WindOrientation.WindOverrideMode.Multiply)
			{
				str = this.multiplyValue.ToString(CultureInfo.InvariantCulture);
			}
			return str + " (" + this.mode.ToString() + ")";
		}

		// Token: 0x04007F09 RID: 32521
		public WindOrientation.WindOverrideMode mode;

		// Token: 0x04007F0A RID: 32522
		public float customValue;

		// Token: 0x04007F0B RID: 32523
		public float additiveValue;

		// Token: 0x04007F0C RID: 32524
		public float multiplyValue;

		// Token: 0x02002CB7 RID: 11447
		public enum WindOverrideMode
		{
			// Token: 0x0400FB50 RID: 64336
			Custom,
			// Token: 0x0400FB51 RID: 64337
			Global,
			// Token: 0x0400FB52 RID: 64338
			Additive,
			// Token: 0x0400FB53 RID: 64339
			Multiply
		}
	}
}
