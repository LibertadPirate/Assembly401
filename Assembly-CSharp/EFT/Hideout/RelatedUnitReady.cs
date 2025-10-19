using System;

namespace EFT.Hideout
{
	// Token: 0x02001444 RID: 5188
	[Serializable]
	public class RelatedUnitReady : GClass2454
	{
		// Token: 0x170018E9 RID: 6377
		// (get) Token: 0x0600A671 RID: 42609 RVA: 0x001E680B File Offset: 0x001E4A0B
		public override EPanelType Type
		{
			get
			{
				return EPanelType.UnitReady;
			}
		}
	}
}
