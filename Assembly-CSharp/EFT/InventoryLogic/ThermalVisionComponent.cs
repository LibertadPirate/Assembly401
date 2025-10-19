using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018FD RID: 6397
	public class ThermalVisionComponent : GClass3379, ITogglableComponentContainer<TogglableComponent>, ITogglableComponentContainer, IItemComponent
	{
		// Token: 0x1700204C RID: 8268
		// (get) Token: 0x0600C725 RID: 50981 RVA: 0x001FB5F0 File Offset: 0x001F97F0
		public TogglableComponent Togglable { get; }

		// Token: 0x1700204D RID: 8269
		// (get) Token: 0x0600C726 RID: 50982 RVA: 0x001FB5F8 File Offset: 0x001F97F8
		public ITogglableComponent Togglable
		{
			get
			{
				return this.Togglable;
			}
		}

		// Token: 0x0600C727 RID: 50983 RVA: 0x001FB600 File Offset: 0x001F9800
		public ThermalVisionComponent(Item item, GInterface406 template, TogglableComponent togglable) : base(item)
		{
			this.Template = template;
			this.Togglable = togglable;
		}

		// Token: 0x04009C69 RID: 40041
		public readonly GInterface406 Template;

		// Token: 0x020030F5 RID: 12533
		public enum SelectablePalette
		{
			// Token: 0x0401099F RID: 67999
			Fusion,
			// Token: 0x040109A0 RID: 68000
			Rainbow,
			// Token: 0x040109A1 RID: 68001
			WhiteHot,
			// Token: 0x040109A2 RID: 68002
			BlackHot
		}
	}
}
