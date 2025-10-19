using System;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012AC RID: 4780
	public class ClientQuickGrenadeThrowHandsController : Player.QuickGrenadeThrowHandsController
	{
		// Token: 0x06009970 RID: 39280 RVA: 0x001DDD1E File Offset: 0x001DBF1E
		public static ClientQuickGrenadeThrowHandsController smethod_11(ClientPlayer player, ThrowWeapItemClass item)
		{
			return Player.QuickGrenadeThrowHandsController.smethod_9<ClientQuickGrenadeThrowHandsController>(player, item);
		}

		// Token: 0x06009971 RID: 39281 RVA: 0x004C91F8 File Offset: 0x004C73F8
		public static Task<ClientQuickGrenadeThrowHandsController> smethod_12(ClientPlayer player, string itemId)
		{
			if (string.IsNullOrEmpty(itemId))
			{
				throw new Exception("Invalid itemId");
			}
			ThrowWeapItemClass item = player.InventoryController.FindItem<ThrowWeapItemClass>(itemId);
			return Player.QuickGrenadeThrowHandsController.smethod_10<ClientQuickGrenadeThrowHandsController>(player, item);
		}

		// Token: 0x06009972 RID: 39282 RVA: 0x004C922C File Offset: 0x004C742C
		public override void vmethod_2(float timeSinceSafetyLevelRemoved, Vector3 position, Quaternion rotation, Vector3 force, bool lowThrow)
		{
			base.vmethod_2(timeSinceSafetyLevelRemoved, position, rotation, force, lowThrow);
			this.GrenadePacket.GrenadeThrowData.HasThrowData = true;
			this.GrenadePacket.GrenadeThrowData.ThrowGrenadeRotation = rotation;
			this.GrenadePacket.GrenadeThrowData.ThrowGreanadePosition = position;
			this.GrenadePacket.GrenadeThrowData.ThrowForce = force;
			this.GrenadePacket.GrenadeThrowData.LowThrow = lowThrow;
		}

		// Token: 0x06009973 RID: 39283 RVA: 0x001DDD27 File Offset: 0x001DBF27
		public override void vmethod_0()
		{
			this.GrenadePacket.Cook = true;
			base.vmethod_0();
		}

		// Token: 0x04007D5F RID: 32095
		public GrenadePacketStruct GrenadePacket;
	}
}
