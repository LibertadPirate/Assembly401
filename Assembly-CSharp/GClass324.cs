using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000380 RID: 896
public class GClass324 : BaseBrain
{
	// Token: 0x06001D14 RID: 7444 RVA: 0x002E9024 File Offset: 0x002E7224
	public GClass324(BotOwner owner) : base(owner)
	{
		Class102 layer = new Class102(owner, 90);
		base.method_0(5, layer, false);
		GClass85 layer2 = new GClass85(owner, 70);
		GClass140 layer3 = new GClass140(owner, 65);
		base.method_0(7, layer3, true);
		base.method_0(6, layer2, true);
		this.Gclass98_0 = new GClass98(owner, 61);
		base.method_0(1, this.Gclass98_0, true);
		this.EzombieMode_0 = GClass324.GetZombieModeByDifficulty(this.Owner.Profile.Info.Settings.BotDifficulty);
		this.Gclass98_0.SetZombieMode(this.EzombieMode_0);
		this.Class101_0 = new Class101(owner, 30);
		base.method_0(2, this.Class101_0, true);
		GClass99 layer4 = new GClass99(owner, 11);
		base.method_0(3, layer4, true);
		this.Owner.GameEventsData.HalloweenGameEvent.OnCallAction += this.method_7;
		Vector3 nearestPursuitCenter = this.Owner.BotsController.EventsController.BotHalloweenWithZombies.GetNearestPursuitCenter(this.Owner);
		this.method_6(nearestPursuitCenter);
		this.Owner.GetPlayer.MovementContext.SetCharacterMovementSpeed((float)((this.EzombieMode_0 == GClass98.EZombieMode.Fast) ? 1 : 0), true);
		this.Owner.Loyalty.MarkAsCanBeFreeKilled();
	}

	// Token: 0x170004DB RID: 1243
	// (get) Token: 0x06001D15 RID: 7445 RVA: 0x0018A34E File Offset: 0x0018854E
	public GClass98.EZombieMode CurrentZombieMode
	{
		get
		{
			return this.Gclass98_0.CurrentZombieMode;
		}
	}

	// Token: 0x06001D16 RID: 7446 RVA: 0x002E9174 File Offset: 0x002E7374
	public override void ManualUpdate()
	{
		base.ManualUpdate();
		if (this.EzombieMode_0 != GClass98.EZombieMode.Shooting)
		{
			Item item = this.Owner.GetPlayer.HandsController.Item;
			Item containedItem = this.Owner.GetPlayer.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Scabbard).ContainedItem;
			if (item != containedItem)
			{
				this.Owner.WeaponManager.Selector.ChangeToMelee();
			}
		}
	}

	// Token: 0x06001D17 RID: 7447 RVA: 0x002E91E4 File Offset: 0x002E73E4
	public void method_6(Vector3 point)
	{
		GClass324.Class232 @class = new GClass324.Class232();
		@class.gclass324_0 = this;
		@class.point = point;
		Vector3 normalized = (this.Owner.Position - @class.point).normalized;
		CustomNavigationPoint customNavigationPoint = null;
		float minSpawnDistToPlayer = this.Owner.BotsController.EventsController.BotHalloweenWithZombies.MinSpawnDistToPlayer;
		@class.sDistTooClose = minSpawnDistToPlayer * minSpawnDistToPlayer;
		@class.allPlayers = Singleton<GameWorld>.Instance.AllAlivePlayersList.Where(new Func<Player, bool>(@class.method_0));
		for (float num = minSpawnDistToPlayer; num <= minSpawnDistToPlayer * 3f; num += 20f)
		{
			Vector3 pos = @class.point + normalized * num;
			customNavigationPoint = this.Owner.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(@class.method_1), false, 1000);
			if (customNavigationPoint != null && customNavigationPoint.Position.SqrDistance(@class.point) > @class.sDistTooClose)
			{
				break;
			}
		}
		UnityEngine.Debug.DrawRay(@class.point, Vector3.up * 88f, Color.green, 15f);
		if (customNavigationPoint != null)
		{
			UnityEngine.Debug.DrawRay(customNavigationPoint.Position, Vector3.up * 66f, Color.yellow, 15f);
			this.Owner.Mover.Teleport(customNavigationPoint.Position);
		}
	}

	// Token: 0x06001D18 RID: 7448 RVA: 0x0018A35B File Offset: 0x0018855B
	public static GClass98.EZombieMode GetZombieModeByDifficulty(BotDifficulty difficulty)
	{
		switch (difficulty)
		{
		case BotDifficulty.easy:
			return GClass98.EZombieMode.Slow;
		case BotDifficulty.normal:
			return GClass98.EZombieMode.Fast;
		case BotDifficulty.hard:
			return GClass98.EZombieMode.Shooting;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x06001D19 RID: 7449 RVA: 0x002E9340 File Offset: 0x002E7540
	public void method_7(Vector3 positionToCheck, float callRadiusSqr, GClass674 activePursuit)
	{
		if (this.Owner.GetPlayer.Position.SqrDistance(positionToCheck) > callRadiusSqr)
		{
			return;
		}
		this.Gclass674_0 = activePursuit;
		this.Class101_0.SetActivePursuit(this.Gclass674_0);
		this.Owner.BotsGroup.AddPointToSearch(positionToCheck, 1000f, this.Owner, true, true);
	}

	// Token: 0x06001D1A RID: 7450 RVA: 0x002E93A0 File Offset: 0x002E75A0
	public override string ShortName()
	{
		switch (this.Gclass98_0.CurrentZombieMode)
		{
		case GClass98.EZombieMode.Slow:
			return "InfectedSlow";
		case GClass98.EZombieMode.Fast:
			return "InfectedFast";
		case GClass98.EZombieMode.Shooting:
			return "InfectedShooting";
		default:
			return "Zombie[?]";
		}
	}

	// Token: 0x06001D1B RID: 7451 RVA: 0x0018A37A File Offset: 0x0018857A
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, -1, -1, -1);
	}

	// Token: 0x06001D1C RID: 7452 RVA: 0x0018A387 File Offset: 0x00188587
	public void SetCanAttack(bool canAttack)
	{
		if (canAttack)
		{
			base.method_3(5);
			return;
		}
		base.method_1(5);
	}

	// Token: 0x06001D1D RID: 7453 RVA: 0x0018A39B File Offset: 0x0018859B
	public override void Dispose()
	{
		this.Owner.GameEventsData.HalloweenGameEvent.OnCallAction -= this.method_7;
		base.Dispose();
	}

	// Token: 0x0400144B RID: 5195
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400144C RID: 5196
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x0400144D RID: 5197
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x0400144E RID: 5198
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x0400144F RID: 5199
	[NonSerialized]
	public const int Int_4 = 6;

	// Token: 0x04001450 RID: 5200
	[NonSerialized]
	public const int Int_5 = 7;

	// Token: 0x04001451 RID: 5201
	[NonSerialized]
	public GClass674 Gclass674_0;

	// Token: 0x04001452 RID: 5202
	[NonSerialized]
	public GClass98 Gclass98_0;

	// Token: 0x04001453 RID: 5203
	[NonSerialized]
	public GClass98.EZombieMode EzombieMode_0;

	// Token: 0x04001454 RID: 5204
	[NonSerialized]
	public Class101 Class101_0;

	// Token: 0x020022A8 RID: 8872
	[CompilerGenerated]
	public class Class232
	{
		// Token: 0x06010EC4 RID: 69316 RVA: 0x00230187 File Offset: 0x0022E387
		public bool method_0(Player x)
		{
			return !x.IsAI || this.gclass324_0.Owner.EnemiesController.IsEnemy(x);
		}

		// Token: 0x06010EC5 RID: 69317 RVA: 0x00645C98 File Offset: 0x00643E98
		public bool method_1(GroupPoint pointToCheck)
		{
			using (IEnumerator<Player> enumerator = this.allPlayers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if ((enumerator.Current.Position - pointToCheck.Position).sqrMagnitude < this.sDistTooClose)
					{
						return false;
					}
				}
			}
			return pointToCheck.Position.SqrDistance(this.point) > this.sDistTooClose;
		}

		// Token: 0x0400D14F RID: 53583
		public GClass324 gclass324_0;

		// Token: 0x0400D150 RID: 53584
		public IEnumerable<Player> allPlayers;

		// Token: 0x0400D151 RID: 53585
		public float sDistTooClose;

		// Token: 0x0400D152 RID: 53586
		public Vector3 point;
	}
}
