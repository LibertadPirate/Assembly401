using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018EA RID: 6378
	public class NightVisionComponent : GClass3379, ITogglableComponentContainer<TogglableComponent>, ITogglableComponentContainer, IItemComponent
	{
		// Token: 0x17002013 RID: 8211
		// (get) Token: 0x0600C6B8 RID: 50872 RVA: 0x001FB23E File Offset: 0x001F943E
		public TogglableComponent Togglable { get; }

		// Token: 0x17002014 RID: 8212
		// (get) Token: 0x0600C6B9 RID: 50873 RVA: 0x001FB246 File Offset: 0x001F9446
		public ITogglableComponent Togglable
		{
			get
			{
				return this.Togglable;
			}
		}

		// Token: 0x0600C6BA RID: 50874 RVA: 0x001FB24E File Offset: 0x001F944E
		public NightVisionComponent(Item item, GInterface401 template, TogglableComponent togglable) : base(item)
		{
			this.Template = template;
			this.Togglable = togglable;
		}

		// Token: 0x04009C48 RID: 40008
		public readonly GInterface401 Template;

		// Token: 0x020030EE RID: 12526
		public enum EMask
		{
			// Token: 0x04010986 RID: 67974
			Thermal,
			// Token: 0x04010987 RID: 67975
			Anvis,
			// Token: 0x04010988 RID: 67976
			Binocular,
			// Token: 0x04010989 RID: 67977
			GasMask,
			// Token: 0x0401098A RID: 67978
			OldMonocular
		}
	}
}
