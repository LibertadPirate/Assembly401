using System;

namespace Interpolation
{
	// Token: 0x02000CC2 RID: 3266
	[Flags]
	public enum EBoundType
	{
		// Token: 0x04005946 RID: 22854
		Unknown = 0,
		// Token: 0x04005947 RID: 22855
		Less = 1,
		// Token: 0x04005948 RID: 22856
		LessOrEqual = 3,
		// Token: 0x04005949 RID: 22857
		Equals = 6,
		// Token: 0x0400594A RID: 22858
		GreaterOrEqual = 13,
		// Token: 0x0400594B RID: 22859
		Greater = 27
	}
}
