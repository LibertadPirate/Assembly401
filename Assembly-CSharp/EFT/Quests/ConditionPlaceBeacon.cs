using System;

namespace EFT.Quests
{
	// Token: 0x02002155 RID: 8533
	public class ConditionPlaceBeacon : ConditionZone
	{
		// Token: 0x17002C18 RID: 11288
		// (get) Token: 0x060109EC RID: 68076 RVA: 0x0022CF0F File Offset: 0x0022B10F
		public override string FormattedDescription
		{
			get
			{
				return string.Format(base.FormattedDescription, this.zoneId, this.plantTime);
			}
		}

		// Token: 0x0400CC3A RID: 52282
		public float plantTime;
	}
}
