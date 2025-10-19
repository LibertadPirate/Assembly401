using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018CC RID: 6348
	public class FoodDrinkComponent : GClass3379, IRelativeComponent, IItemComponent
	{
		// Token: 0x17001FD1 RID: 8145
		// (get) Token: 0x0600C649 RID: 50761 RVA: 0x001FAEEE File Offset: 0x001F90EE
		public float MaxResource
		{
			get
			{
				return this.Ginterface390_0.MaxResource;
			}
		}

		// Token: 0x17001FD2 RID: 8146
		// (get) Token: 0x0600C64A RID: 50762 RVA: 0x001FAEFB File Offset: 0x001F90FB
		public float RelativeValue
		{
			get
			{
				return this.HpPercent / this.MaxResource;
			}
		}

		// Token: 0x0600C64B RID: 50763 RVA: 0x001FAF0A File Offset: 0x001F910A
		public FoodDrinkComponent(Item item, GInterface390 template) : base(item)
		{
			this.Ginterface390_0 = template;
			this.HpPercent = template.MaxResource;
		}

		// Token: 0x04009C13 RID: 39955
		[GAttribute25]
		public float HpPercent;

		// Token: 0x04009C14 RID: 39956
		[NonSerialized]
		public GInterface390 Ginterface390_0;
	}
}
