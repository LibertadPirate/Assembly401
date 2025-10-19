using System;

namespace EFT.Quests
{
	// Token: 0x02002150 RID: 8528
	public class ConditionLeaveItemAtLocation : ConditionZone
	{
		// Token: 0x17002C12 RID: 11282
		// (get) Token: 0x060109DE RID: 68062 RVA: 0x0022CE46 File Offset: 0x0022B046
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, this.zoneId, this.plantTime);
			}
		}

		// Token: 0x0400CC36 RID: 52278
		public float plantTime;
	}
}
