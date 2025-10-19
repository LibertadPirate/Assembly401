using System;

namespace EFT
{
	// Token: 0x020012B0 RID: 4784
	public class ClientPortableRangeFinderController : PortableRangeFinderController
	{
		// Token: 0x06009982 RID: 39298 RVA: 0x001DDDBA File Offset: 0x001DBFBA
		public override void CompassStateHandler(bool isActive)
		{
			this.UsableItemPacket.CompassPacket = new GStruct367(isActive);
			base.CompassStateHandler(isActive);
		}

		// Token: 0x06009983 RID: 39299 RVA: 0x001DDDD4 File Offset: 0x001DBFD4
		public override void ShowGesture(EInteraction gesture)
		{
			this.UsableItemPacket.Gesture = gesture;
			base.ShowGesture(gesture);
		}

		// Token: 0x06009984 RID: 39300 RVA: 0x001DDDE9 File Offset: 0x001DBFE9
		public override bool ExamineWeapon()
		{
			bool flag = base.ExamineWeapon();
			if (flag)
			{
				this.UsableItemPacket.ExamineWeapon = true;
			}
			return flag;
		}

		// Token: 0x06009985 RID: 39301 RVA: 0x004C9444 File Offset: 0x004C7644
		public override void SetInventoryOpened(bool opened)
		{
			this.UsableItemPacket.EnableInventoryPacket = new GStruct372
			{
				EnableInventory = true,
				InventoryStatus = opened
			};
			base.SetInventoryOpened(opened);
		}

		// Token: 0x06009986 RID: 39302 RVA: 0x004C947C File Offset: 0x004C767C
		public override void SetAim(bool value)
		{
			bool isAiming = this.IsAiming;
			base.SetAim(value);
			if (this.IsAiming != isAiming)
			{
				this.UsableItemPacket.ToggleAim = true;
				this.UsableItemPacket.IsAiming = this.IsAiming;
			}
		}

		// Token: 0x06009987 RID: 39303 RVA: 0x001DDE00 File Offset: 0x001DC000
		public override void Hide()
		{
			base.Hide();
			this.UsableItemPacket.HideItem = true;
		}

		// Token: 0x04007D63 RID: 32099
		public GStruct391 UsableItemPacket;
	}
}
