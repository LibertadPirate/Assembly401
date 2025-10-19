using System;
using System.Threading.Tasks;

namespace EFT
{
	// Token: 0x020012A8 RID: 4776
	public class ClientEmptyHandsController : Player.EmptyHandsController
	{
		// Token: 0x0600994B RID: 39243 RVA: 0x001DDB2E File Offset: 0x001DBD2E
		public static ClientEmptyHandsController smethod_9(ClientPlayer player)
		{
			return Player.EmptyHandsController.smethod_6<ClientEmptyHandsController>(player);
		}

		// Token: 0x0600994C RID: 39244 RVA: 0x001DDB36 File Offset: 0x001DBD36
		public static Task<ClientEmptyHandsController> smethod_10(ClientPlayer player)
		{
			return Player.EmptyHandsController.smethod_7<ClientEmptyHandsController>(player);
		}

		// Token: 0x0600994D RID: 39245 RVA: 0x001DDB3E File Offset: 0x001DBD3E
		public override void CompassStateHandler(bool isActive)
		{
			this.EmptyHandPacket.CompassPacket = new GStruct367(isActive);
			base.CompassStateHandler(isActive);
		}

		// Token: 0x0600994E RID: 39246 RVA: 0x001DDB58 File Offset: 0x001DBD58
		public override void ShowGesture(EInteraction gesture)
		{
			this.EmptyHandPacket.Gesture = gesture;
			base.ShowGesture(gesture);
		}

		// Token: 0x0600994F RID: 39247 RVA: 0x004C8F8C File Offset: 0x004C718C
		public override void SetInventoryOpened(bool opened)
		{
			this.EmptyHandPacket.EnableInventoryPacket = new GStruct372
			{
				EnableInventory = true,
				InventoryStatus = opened
			};
			base.SetInventoryOpened(opened);
		}

		// Token: 0x04007D5C RID: 32092
		public GStruct371 EmptyHandPacket;
	}
}
