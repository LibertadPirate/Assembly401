using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018DC RID: 6364
	public class LightComponent : GClass3379
	{
		// Token: 0x17001FF7 RID: 8183
		// (get) Token: 0x0600C686 RID: 50822 RVA: 0x001FB081 File Offset: 0x001F9281
		// (set) Token: 0x0600C687 RID: 50823 RVA: 0x001FB089 File Offset: 0x001F9289
		[GAttribute25]
		public int SelectedMode
		{
			get
			{
				return this.Int_0;
			}
			set
			{
				this.Int_0 = this.method_0(value);
			}
		}

		// Token: 0x0600C688 RID: 50824 RVA: 0x001FB098 File Offset: 0x001F9298
		public LightComponent(Item item, GInterface396 template) : base(item)
		{
			this.Ginterface396_0 = template;
		}

		// Token: 0x0600C689 RID: 50825 RVA: 0x0054F080 File Offset: 0x0054D280
		public FirearmLightStateStruct GetLightState(bool toggleActive = false, bool switchMod = false)
		{
			return new FirearmLightStateStruct
			{
				Id = this.Item.Id,
				IsActive = (toggleActive ? (!this.IsActive) : this.IsActive),
				LightMode = (switchMod ? this.method_0(this.Int_0 + 1) : this.Int_0)
			};
		}

		// Token: 0x0600C68A RID: 50826 RVA: 0x001FB0A8 File Offset: 0x001F92A8
		public bool SetLightState(FirearmLightStateStruct state)
		{
			if (state.IsActive == this.IsActive && state.LightMode == this.SelectedMode)
			{
				return false;
			}
			this.IsActive = state.IsActive;
			this.SelectedMode = state.LightMode;
			return true;
		}

		// Token: 0x0600C68B RID: 50827 RVA: 0x001FB0E1 File Offset: 0x001F92E1
		public int method_0(int value)
		{
			if (this.Ginterface396_0.ModesCount <= 0)
			{
				return value;
			}
			return value % this.Ginterface396_0.ModesCount;
		}

		// Token: 0x04009C2D RID: 39981
		[GAttribute25]
		public bool IsActive;

		// Token: 0x04009C2E RID: 39982
		[NonSerialized]
		public GInterface396 Ginterface396_0;

		// Token: 0x04009C2F RID: 39983
		[NonSerialized]
		public int Int_0;
	}
}
