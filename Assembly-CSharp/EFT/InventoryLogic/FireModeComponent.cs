using System;
using System.Runtime.CompilerServices;
using Diz.Binding;

namespace EFT.InventoryLogic
{
	// Token: 0x020018C8 RID: 6344
	public class FireModeComponent : GClass3379
	{
		// Token: 0x17001FCA RID: 8138
		// (get) Token: 0x0600C63C RID: 50748 RVA: 0x001FAE60 File Offset: 0x001F9060
		public Weapon.EFireMode[] AvailableEFireModes
		{
			get
			{
				return this.Ginterface388_0.AvailablEFireModes;
			}
		}

		// Token: 0x17001FCB RID: 8139
		// (get) Token: 0x0600C63D RID: 50749 RVA: 0x001FAE6D File Offset: 0x001F906D
		public int BurstShotsCount
		{
			get
			{
				return this.Ginterface388_0.BurstShotsCount;
			}
		}

		// Token: 0x0600C63E RID: 50750 RVA: 0x0054E834 File Offset: 0x0054CA34
		public void SetFireMode(Weapon.EFireMode fireMode)
		{
			FireModeComponent.Class2292 @class = new FireModeComponent.Class2292();
			@class.fireMode = fireMode;
			if (Array.FindIndex<Weapon.EFireMode>(this.Ginterface388_0.AvailablEFireModes, new Predicate<Weapon.EFireMode>(@class.method_0)) >= 0)
			{
				this.FireMode = @class.fireMode;
			}
			this.OnChanged.Invoke();
			this.Item.UpdateAttributes();
		}

		// Token: 0x0600C63F RID: 50751 RVA: 0x001FAE7A File Offset: 0x001F907A
		public FireModeComponent(Item item, GInterface388 template) : base(item)
		{
			this.Ginterface388_0 = template;
			this.FireMode = this.Ginterface388_0.AvailablEFireModes[0];
		}

		// Token: 0x0600C640 RID: 50752 RVA: 0x0054E890 File Offset: 0x0054CA90
		public Weapon.EFireMode GetNextFireMode()
		{
			int num = 0;
			Weapon.EFireMode[] availablEFireModes = this.Ginterface388_0.AvailablEFireModes;
			while (num < availablEFireModes.Length && availablEFireModes[num] != this.FireMode)
			{
				num++;
			}
			num = (num + 1) % availablEFireModes.Length;
			return availablEFireModes[num];
		}

		// Token: 0x0600C641 RID: 50753 RVA: 0x0054E8D0 File Offset: 0x0054CAD0
		public Weapon.EFireMode GetForceAutoFireMode()
		{
			Weapon.EFireMode[] availablEFireModes = this.Ginterface388_0.AvailablEFireModes;
			int num = Array.IndexOf<Weapon.EFireMode>(availablEFireModes, Weapon.EFireMode.fullauto);
			if (num >= 0)
			{
				return availablEFireModes[num];
			}
			num = Array.IndexOf<Weapon.EFireMode>(availablEFireModes, Weapon.EFireMode.burst);
			if (num >= 0)
			{
				return availablEFireModes[num];
			}
			num = Array.IndexOf<Weapon.EFireMode>(availablEFireModes, Weapon.EFireMode.doublet);
			if (num >= 0)
			{
				return availablEFireModes[num];
			}
			num = Array.IndexOf<Weapon.EFireMode>(availablEFireModes, Weapon.EFireMode.doubleaction);
			if (num >= 0)
			{
				return availablEFireModes[num];
			}
			return this.FireMode;
		}

		// Token: 0x04009C0C RID: 39948
		[NonSerialized]
		public GInterface388 Ginterface388_0;

		// Token: 0x04009C0D RID: 39949
		[NonSerialized]
		public BindableEvent OnChanged = new BindableEvent();

		// Token: 0x04009C0E RID: 39950
		[GAttribute25]
		public Weapon.EFireMode FireMode;

		// Token: 0x020030E3 RID: 12515
		[CompilerGenerated]
		public class Class2292
		{
			// Token: 0x06013E20 RID: 81440 RVA: 0x0024FE83 File Offset: 0x0024E083
			public bool method_0(Weapon.EFireMode mode)
			{
				return mode == this.fireMode;
			}

			// Token: 0x0401096E RID: 67950
			public Weapon.EFireMode fireMode;
		}
	}
}
