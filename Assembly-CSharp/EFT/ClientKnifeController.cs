using System;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.InventoryLogic;

namespace EFT
{
	// Token: 0x020012AA RID: 4778
	public class ClientKnifeController : Player.KnifeController
	{
		// Token: 0x06009962 RID: 39266 RVA: 0x001DDCA1 File Offset: 0x001DBEA1
		public static ClientKnifeController smethod_11(ClientPlayer player, KnifeComponent knife)
		{
			return Player.KnifeController.smethod_9<ClientKnifeController>(player, knife);
		}

		// Token: 0x06009963 RID: 39267 RVA: 0x004C90C0 File Offset: 0x004C72C0
		public static Task<ClientKnifeController> smethod_12(ClientPlayer player, string itemId)
		{
			if (string.IsNullOrEmpty(itemId))
			{
				throw new Exception("Invalid itemId");
			}
			KnifeComponent itemComponent = player.InventoryController.FindItem<KnifeItemClass>(itemId).GetItemComponent<KnifeComponent>();
			if (itemComponent == null)
			{
				throw new Exception("Item does not have a KnifeComponent");
			}
			return Player.KnifeController.smethod_10<ClientKnifeController>(player, itemComponent);
		}

		// Token: 0x06009964 RID: 39268 RVA: 0x001DDCAA File Offset: 0x001DBEAA
		public override void ExamineWeapon()
		{
			this.KnifePacket.ExamineWeapon = true;
			base.ExamineWeapon();
		}

		// Token: 0x06009965 RID: 39269 RVA: 0x004C9108 File Offset: 0x004C7308
		public override bool MakeKnifeKick()
		{
			bool flag = base.MakeKnifeKick();
			this.KnifePacket.MakeKnifeKick = flag;
			return flag;
		}

		// Token: 0x06009966 RID: 39270 RVA: 0x001DDCBE File Offset: 0x001DBEBE
		public override void BrakeCombo()
		{
			this.KnifePacket.BrakeCombo = true;
			base.BrakeCombo();
		}

		// Token: 0x06009967 RID: 39271 RVA: 0x004C912C File Offset: 0x004C732C
		public override bool MakeAlternativeKick()
		{
			bool flag = base.MakeAlternativeKick();
			this.KnifePacket.MakeKnifeKick = flag;
			this.KnifePacket.AlternativeKick = flag;
			return flag;
		}

		// Token: 0x06009968 RID: 39272 RVA: 0x001DDCD2 File Offset: 0x001DBED2
		public override void CompassStateHandler(bool isActive)
		{
			this.KnifePacket.CompassPacket = new GStruct367(isActive);
			base.CompassStateHandler(isActive);
		}

		// Token: 0x06009969 RID: 39273 RVA: 0x001DDCEC File Offset: 0x001DBEEC
		public override void ShowGesture(EInteraction gesture)
		{
			this.KnifePacket.Gesture = gesture;
			base.ShowGesture(gesture);
		}

		// Token: 0x0600996A RID: 39274 RVA: 0x004C915C File Offset: 0x004C735C
		public override void SetInventoryOpened(bool opened)
		{
			this.KnifePacket.EnableInventoryPacket = new GStruct372
			{
				EnableInventory = true,
				InventoryStatus = opened
			};
			base.SetInventoryOpened(opened);
		}

		// Token: 0x0600996B RID: 39275 RVA: 0x004C9194 File Offset: 0x004C7394
		public override ShotInfoClass vmethod_0(Player.GStruct182 hit, BallisticCollider ballisticCollider)
		{
			ShotInfoClass shotInfoClass = base.vmethod_0(hit, ballisticCollider);
			ref this.KnifePacket.AddHit(hit, ballisticCollider, shotInfoClass, this.LastKickType);
			return shotInfoClass;
		}

		// Token: 0x04007D5E RID: 32094
		public GStruct380 KnifePacket;
	}
}
