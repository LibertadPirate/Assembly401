using System;
using System.Threading.Tasks;
using EFT.InventoryLogic;

namespace EFT
{
	// Token: 0x020012AB RID: 4779
	public class ClientMedsController : Player.MedsController
	{
		// Token: 0x0600996D RID: 39277 RVA: 0x001DDD09 File Offset: 0x001DBF09
		public static ClientMedsController smethod_11(ClientPlayer player, Item item, GStruct382<EBodyPart> bodyParts, float amount, int animationVariant)
		{
			return Player.MedsController.smethod_6<ClientMedsController>(player, item, bodyParts, amount, animationVariant);
		}

		// Token: 0x0600996E RID: 39278 RVA: 0x004C91C0 File Offset: 0x004C73C0
		public static Task<ClientMedsController> smethod_12(ClientPlayer player, string itemId, GStruct382<EBodyPart> bodyParts, float amount, int animationVariant)
		{
			if (string.IsNullOrEmpty(itemId))
			{
				throw new Exception("Invalid itemId");
			}
			Item item = player.InventoryController.FindItem<Item>(itemId);
			return Player.MedsController.smethod_7<ClientMedsController>(player, item, bodyParts, amount, animationVariant);
		}
	}
}
