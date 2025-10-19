using System;
using System.ComponentModel;

namespace EFT.InventoryLogic
{
	// Token: 0x020018FB RID: 6395
	public class TagComponent : GClass3379
	{
		// Token: 0x1700203B RID: 8251
		// (get) Token: 0x0600C712 RID: 50962 RVA: 0x001FB5C2 File Offset: 0x001F97C2
		public bool IsEmpty
		{
			get
			{
				return string.IsNullOrEmpty(this.Name) && this.Color == 0;
			}
		}

		// Token: 0x0600C713 RID: 50963 RVA: 0x001FB5DC File Offset: 0x001F97DC
		public TagComponent(Item item) : base(item)
		{
		}

		// Token: 0x0600C714 RID: 50964 RVA: 0x00550130 File Offset: 0x0054E330
		public GStruct154<GClass3441> Set(string name, int color, bool simulate)
		{
			string name2 = this.Name;
			int color2 = this.Color;
			if (!simulate)
			{
				this.Name = name;
				this.Color = color;
			}
			return new GClass3441(this, name, color, name2, color2);
		}

		// Token: 0x04009C67 RID: 40039
		[DefaultValue(0)]
		[GAttribute25]
		public int Color;

		// Token: 0x04009C68 RID: 40040
		[DefaultValue("")]
		[GAttribute25]
		public string Name = string.Empty;
	}
}
