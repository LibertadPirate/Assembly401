using System;
using EFT.UI;

namespace EFT.Hideout
{
	// Token: 0x02001445 RID: 5189
	[Serializable]
	public class RelatedCustomPrefabData : RelatedData
	{
		// Token: 0x170018EA RID: 6378
		// (get) Token: 0x0600A673 RID: 42611 RVA: 0x001E6816 File Offset: 0x001E4A16
		public override bool IsActive
		{
			get
			{
				return this.PanelPrefab != null;
			}
		}

		// Token: 0x170018EB RID: 6379
		// (get) Token: 0x0600A674 RID: 42612 RVA: 0x001E6824 File Offset: 0x001E4A24
		public override object Value
		{
			get
			{
				return this.PanelPrefab;
			}
		}

		// Token: 0x170018EC RID: 6380
		// (get) Token: 0x0600A675 RID: 42613 RVA: 0x001E682C File Offset: 0x001E4A2C
		public override EPanelType Type
		{
			get
			{
				return EPanelType.CustomPrefab;
			}
		}

		// Token: 0x040086AD RID: 34477
		public UIElement PanelPrefab;
	}
}
