using System;

namespace EFT.Quests
{
	// Token: 0x02002167 RID: 8551
	public class ConditionZone : ConditionMultipleTargets
	{
		// Token: 0x17002C20 RID: 11296
		// (get) Token: 0x06010A0F RID: 68111 RVA: 0x0022D067 File Offset: 0x0022B267
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, this.zoneId);
			}
		}

		// Token: 0x0400CC55 RID: 52309
		public string zoneId;
	}
}
