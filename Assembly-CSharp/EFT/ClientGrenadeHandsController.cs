using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012A9 RID: 4777
	public class ClientGrenadeHandsController : Player.GrenadeHandsController
	{
		// Token: 0x06009951 RID: 39249 RVA: 0x001DDB75 File Offset: 0x001DBD75
		public static ClientGrenadeHandsController smethod_11(ClientPlayer player, ThrowWeapItemClass item)
		{
			return Player.GrenadeHandsController.smethod_9<ClientGrenadeHandsController>(player, item);
		}

		// Token: 0x06009952 RID: 39250 RVA: 0x004C8FC4 File Offset: 0x004C71C4
		public static Task<ClientGrenadeHandsController> smethod_12(ClientPlayer player, string itemId)
		{
			if (string.IsNullOrEmpty(itemId))
			{
				throw new Exception("Invalid itemId");
			}
			ThrowWeapItemClass item = player.InventoryController.FindItem<ThrowWeapItemClass>(itemId);
			return Player.GrenadeHandsController.smethod_10<ClientGrenadeHandsController>(player, item);
		}

		// Token: 0x06009953 RID: 39251 RVA: 0x001DDB7E File Offset: 0x001DBD7E
		public override void ExamineWeapon()
		{
			this.GrenadePacket.ExamineWeapon = true;
			base.ExamineWeapon();
		}

		// Token: 0x06009954 RID: 39252 RVA: 0x001DDB92 File Offset: 0x001DBD92
		public override void vmethod_0()
		{
			this.GrenadePacket.Cook = true;
			base.vmethod_0();
		}

		// Token: 0x06009955 RID: 39253 RVA: 0x001DDBA6 File Offset: 0x001DBDA6
		public override void PullRingForHighThrow()
		{
			this.GrenadePacket.PullRingForHighThrow = true;
			base.PullRingForHighThrow();
		}

		// Token: 0x06009956 RID: 39254 RVA: 0x001DDBBA File Offset: 0x001DBDBA
		public override void HighThrow()
		{
			this.GrenadePacket.HighThrow = true;
			base.HighThrow();
		}

		// Token: 0x06009957 RID: 39255 RVA: 0x001DDBCE File Offset: 0x001DBDCE
		public override void PullRingForLowThrow()
		{
			this.GrenadePacket.PullRingForLowThrow = true;
			base.PullRingForLowThrow();
		}

		// Token: 0x06009958 RID: 39256 RVA: 0x001DDBE2 File Offset: 0x001DBDE2
		public override void LowThrow()
		{
			this.GrenadePacket.LowThrow = true;
			base.LowThrow();
		}

		// Token: 0x06009959 RID: 39257 RVA: 0x004C8FF8 File Offset: 0x004C71F8
		public override void ChangeFireMode(Weapon.EFireMode fireMode)
		{
			if (!base.CurrentOperation.CanChangeFireMode(fireMode))
			{
				return;
			}
			Player.GrenadeHandsController.Class1272 currentOperation = base.CurrentOperation;
			if (!(currentOperation is Player.GrenadeHandsController.Class1277))
			{
				if (currentOperation is Player.GrenadeHandsController.TripwireStateManagerClass)
				{
					this.GrenadePacket.ChangeFireModeToIdle = true;
				}
			}
			else
			{
				this.GrenadePacket.ChangeFireModeToPlant = true;
			}
			base.ChangeFireMode(fireMode);
		}

		// Token: 0x0600995A RID: 39258 RVA: 0x001DDBF6 File Offset: 0x001DBDF6
		public override void PlantTripwire()
		{
			this.GrenadePacket.PlantTripwire = true;
			base.PlantTripwire();
		}

		// Token: 0x0600995B RID: 39259 RVA: 0x001DDC0A File Offset: 0x001DBE0A
		public override void CompassStateHandler(bool isActive)
		{
			this.GrenadePacket.CompassPacket = new GStruct367(isActive);
			base.CompassStateHandler(isActive);
		}

		// Token: 0x0600995C RID: 39260 RVA: 0x001DDC24 File Offset: 0x001DBE24
		public override void ActualDrop(Result<IHandsThrowController> controller, float animationSpeed, Action callback, bool fastDrop)
		{
			this.GrenadePacket.HideGrenade = true;
			base.ActualDrop(controller, animationSpeed, callback, fastDrop);
		}

		// Token: 0x0600995D RID: 39261 RVA: 0x001DDC3D File Offset: 0x001DBE3D
		public override void SetInventoryOpened(bool opened)
		{
			this.GrenadePacket.EnableInventoryPacket.EnableInventory = true;
			this.GrenadePacket.EnableInventoryPacket.InventoryStatus = opened;
			base.SetInventoryOpened(opened);
		}

		// Token: 0x0600995E RID: 39262 RVA: 0x004C904C File Offset: 0x004C724C
		public override void vmethod_2(float timeSinceSafetyLevelRemoved, Vector3 position, Quaternion rotation, Vector3 force, bool lowThrow)
		{
			base.vmethod_2(timeSinceSafetyLevelRemoved, position, rotation, force, lowThrow);
			this.GrenadePacket.GrenadeThrowData.HasThrowData = true;
			this.GrenadePacket.GrenadeThrowData.ThrowGrenadeRotation = rotation;
			this.GrenadePacket.GrenadeThrowData.ThrowGreanadePosition = position;
			this.GrenadePacket.GrenadeThrowData.ThrowForce = force;
			this.GrenadePacket.GrenadeThrowData.LowThrow = lowThrow;
		}

		// Token: 0x0600995F RID: 39263 RVA: 0x001DDC68 File Offset: 0x001DBE68
		public override bool CanThrow()
		{
			return !(this._player as ClientPlayer).IsWaitingForNetworkCallback && base.CanThrow();
		}

		// Token: 0x06009960 RID: 39264 RVA: 0x001DDC84 File Offset: 0x001DBE84
		public override void ShowGesture(EInteraction gesture)
		{
			this.GrenadePacket.Gesture = gesture;
			base.ShowGesture(gesture);
		}

		// Token: 0x04007D5D RID: 32093
		public GrenadePacketStruct GrenadePacket;
	}
}
