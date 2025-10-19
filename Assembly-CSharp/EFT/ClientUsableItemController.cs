using System;
using System.Threading.Tasks;
using EFT.InventoryLogic;

namespace EFT
{
	// Token: 0x020012B2 RID: 4786
	public class ClientUsableItemController : Player.UsableItemController
	{
		// Token: 0x06009990 RID: 39312 RVA: 0x001DDE80 File Offset: 0x001DC080
		public static ClientUsableItemController smethod_10(ClientPlayer player, Item item)
		{
			return Player.UsableItemController.smethod_6<ClientUsableItemController>(player, item);
		}

		// Token: 0x06009991 RID: 39313 RVA: 0x004C94F8 File Offset: 0x004C76F8
		public static Task<ClientUsableItemController> smethod_11(ClientPlayer player, string itemId)
		{
			if (string.IsNullOrEmpty(itemId))
			{
				throw new Exception("Invalid itemId");
			}
			PortableRangeFinderItemClass item = player.InventoryController.FindItem<PortableRangeFinderItemClass>(itemId);
			return Player.UsableItemController.smethod_7<ClientUsableItemController>(player, item);
		}

		// Token: 0x06009992 RID: 39314 RVA: 0x001DDE89 File Offset: 0x001DC089
		public override void CompassStateHandler(bool isActive)
		{
			this.UsableItemPacket.CompassPacket = new GStruct367(isActive);
			base.CompassStateHandler(isActive);
		}

		// Token: 0x06009993 RID: 39315 RVA: 0x001DDEA3 File Offset: 0x001DC0A3
		public override void ShowGesture(EInteraction gesture)
		{
			this.UsableItemPacket.Gesture = gesture;
			base.ShowGesture(gesture);
		}

		// Token: 0x06009994 RID: 39316 RVA: 0x001DDEB8 File Offset: 0x001DC0B8
		public override bool ExamineWeapon()
		{
			bool flag = base.ExamineWeapon();
			if (flag)
			{
				this.UsableItemPacket.ExamineWeapon = true;
			}
			return flag;
		}

		// Token: 0x06009995 RID: 39317 RVA: 0x004C952C File Offset: 0x004C772C
		public override void SetInventoryOpened(bool opened)
		{
			this.UsableItemPacket.EnableInventoryPacket = new GStruct372
			{
				EnableInventory = true,
				InventoryStatus = opened
			};
			base.SetInventoryOpened(opened);
		}

		// Token: 0x06009996 RID: 39318 RVA: 0x004C9564 File Offset: 0x004C7764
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

		// Token: 0x04007D65 RID: 32101
		public GStruct391 UsableItemPacket;
	}
}
