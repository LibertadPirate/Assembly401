using System;
using Diz.Binding;

namespace EFT.InventoryLogic
{
	// Token: 0x020018FE RID: 6398
	public class TogglableComponent : GClass3379, ITogglableComponent, IItemComponent
	{
		// Token: 0x1700204E RID: 8270
		// (get) Token: 0x0600C728 RID: 50984 RVA: 0x001FB617 File Offset: 0x001F9817
		public bool On
		{
			get
			{
				return this.On;
			}
		}

		// Token: 0x0600C729 RID: 50985 RVA: 0x001FB61F File Offset: 0x001F981F
		public TogglableComponent(Item item) : base(item)
		{
		}

		// Token: 0x0600C72A RID: 50986 RVA: 0x001FB633 File Offset: 0x001F9833
		public void Toggle()
		{
			this.Set(!this.On, false, false);
		}

		// Token: 0x0600C72B RID: 50987 RVA: 0x001FB647 File Offset: 0x001F9847
		public void ForceToggle(bool targetToggle)
		{
			this.On = !targetToggle;
			this.Set(targetToggle, false, false);
		}

		// Token: 0x0600C72C RID: 50988 RVA: 0x001FB65D File Offset: 0x001F985D
		public void ToggleSilent()
		{
			this.Set(!this.On, false, true);
		}

		// Token: 0x0600C72D RID: 50989 RVA: 0x0055016C File Offset: 0x0054E36C
		public GStruct154<GClass3430> Set(bool value, bool simulate = false, bool silent = false)
		{
			if (this.On == value)
			{
				return new GClass1522("Toggle is already " + value.ToString());
			}
			if (!simulate)
			{
				this.On = value;
				if (!silent)
				{
					this.OnChanged.Invoke();
				}
			}
			return new GClass3430(this, value);
		}

		// Token: 0x04009C6B RID: 40043
		[GAttribute25]
		public bool On;

		// Token: 0x04009C6C RID: 40044
		[NonSerialized]
		public readonly BindableEvent OnChanged = new BindableEvent();
	}
}
