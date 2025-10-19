using System;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.InventoryLogic;

namespace EFT
{
	// Token: 0x020012AD RID: 4781
	public class ClientQuickKnifeKickController : Player.QuickKnifeKickController
	{
		// Token: 0x06009975 RID: 39285 RVA: 0x001DDD43 File Offset: 0x001DBF43
		public static ClientQuickKnifeKickController smethod_11(ClientPlayer player, KnifeComponent knife)
		{
			return Player.QuickKnifeKickController.smethod_9<ClientQuickKnifeKickController>(player, knife);
		}

		// Token: 0x06009976 RID: 39286 RVA: 0x004C92A0 File Offset: 0x004C74A0
		public static Task<ClientQuickKnifeKickController> smethod_12(ClientPlayer player, string itemId)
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
			return Player.QuickKnifeKickController.smethod_10<ClientQuickKnifeKickController>(player, itemComponent);
		}

		// Token: 0x06009977 RID: 39287 RVA: 0x004C92E8 File Offset: 0x004C74E8
		public override ShotInfoClass vmethod_0(Player.GStruct182 hit, BallisticCollider ballisticCollider)
		{
			ShotInfoClass shotInfoClass = base.vmethod_0(hit, ballisticCollider);
			ref this.KnifePacket.AddHit(hit, ballisticCollider, shotInfoClass, this.LastKickType);
			return shotInfoClass;
		}

		// Token: 0x04007D60 RID: 32096
		public GStruct380 KnifePacket;
	}
}
