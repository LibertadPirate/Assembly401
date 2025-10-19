using System;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

// Token: 0x020000DA RID: 218
public abstract class GClass15
{
	// Token: 0x060005CA RID: 1482 RVA: 0x0017951E File Offset: 0x0017771E
	public static GClass14.EPauseReason ToBitMask([CanBeNull] this GClass14.EPauseReason[] reasons, GClass14.EPauseReason defaultPauseReason = GClass14.EPauseReason.All)
	{
		if (reasons != null && reasons.Length != 0)
		{
			return reasons.Aggregate(GClass14.EPauseReason.None, new Func<GClass14.EPauseReason, GClass14.EPauseReason, GClass14.EPauseReason>(GClass15.Class96.class96_0.method_0));
		}
		return defaultPauseReason;
	}

	// Token: 0x02002209 RID: 8713
	[CompilerGenerated]
	[Serializable]
	public class Class96
	{
		// Token: 0x06010D4C RID: 68940 RVA: 0x0022EEEF File Offset: 0x0022D0EF
		public GClass14.EPauseReason method_0(GClass14.EPauseReason current, GClass14.EPauseReason reason)
		{
			return current | reason;
		}

		// Token: 0x0400CFD3 RID: 53203
		public static readonly GClass15.Class96 class96_0 = new GClass15.Class96();

		// Token: 0x0400CFD4 RID: 53204
		public static Func<GClass14.EPauseReason, GClass14.EPauseReason, GClass14.EPauseReason> func_0;
	}
}
