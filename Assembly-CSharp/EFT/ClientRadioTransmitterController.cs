using System;

namespace EFT
{
	// Token: 0x020012B1 RID: 4785
	public class ClientRadioTransmitterController : RadioTransmitterController
	{
		// Token: 0x06009989 RID: 39305 RVA: 0x001DDE1C File Offset: 0x001DC01C
		public override void CompassStateHandler(bool isActive)
		{
			this.UsableItemPacket.CompassPacket = new GStruct367(isActive);
			base.CompassStateHandler(isActive);
		}

		// Token: 0x0600998A RID: 39306 RVA: 0x001DDE36 File Offset: 0x001DC036
		public override void ShowGesture(EInteraction gesture)
		{
			this.UsableItemPacket.Gesture = gesture;
			base.ShowGesture(gesture);
		}

		// Token: 0x0600998B RID: 39307 RVA: 0x001DDE4B File Offset: 0x001DC04B
		public override bool ExamineWeapon()
		{
			bool flag = base.ExamineWeapon();
			if (flag)
			{
				this.UsableItemPacket.ExamineWeapon = true;
			}
			return flag;
		}

		// Token: 0x0600998C RID: 39308 RVA: 0x004C94C0 File Offset: 0x004C76C0
		public override void SetInventoryOpened(bool opened)
		{
			this.UsableItemPacket.EnableInventoryPacket = new GStruct372
			{
				EnableInventory = true,
				InventoryStatus = opened
			};
			base.SetInventoryOpened(opened);
		}

		// Token: 0x0600998D RID: 39309 RVA: 0x001DDE62 File Offset: 0x001DC062
		public override void SetAim(bool value)
		{
		}

		// Token: 0x0600998E RID: 39310 RVA: 0x001DDE64 File Offset: 0x001DC064
		public override void Hide()
		{
			base.Hide();
			this.UsableItemPacket.HideItem = true;
		}

		// Token: 0x04007D64 RID: 32100
		public GStruct391 UsableItemPacket;
	}
}
