using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;

// Token: 0x020011E1 RID: 4577
public class GClass2265 : IStatisticsManager
{
	// Token: 0x14000220 RID: 544
	// (add) Token: 0x06008FAA RID: 36778 RVA: 0x004AC2EC File Offset: 0x004AA4EC
	// (remove) Token: 0x06008FAB RID: 36779 RVA: 0x004AC324 File Offset: 0x004AA524
	public event Action OnUniqueLoot
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170015DE RID: 5598
	// (get) Token: 0x06008FAC RID: 36780 RVA: 0x004AC35C File Offset: 0x004AA55C
	public TimeSpan CurrentSessionLength
	{
		get
		{
			return default(TimeSpan);
		}
	}

	// Token: 0x06008FAD RID: 36781 RVA: 0x001D83EE File Offset: 0x001D65EE
	public void Init(Player player)
	{
		this.Player_0 = player;
	}

	// Token: 0x06008FAE RID: 36782 RVA: 0x004AC374 File Offset: 0x004AA574
	public void BeginStatisticsSession()
	{
		this.DateTime_0 = EFTDateTimeClass.UtcNow;
		this.HashSet_0.Clear();
		if (this.Player_0 != null)
		{
			foreach (Item item in this.Player_0.Profile.Inventory.GetPlayerItems(EPlayerItems.Equipment))
			{
				this.HashSet_0.Add(item.Id);
			}
		}
	}

	// Token: 0x06008FAF RID: 36783 RVA: 0x001D83F7 File Offset: 0x001D65F7
	public void EndStatisticsSession(ExitStatus exitStatus, float pastTime)
	{
	}

	// Token: 0x06008FB0 RID: 36784 RVA: 0x004AC404 File Offset: 0x004AA604
	public void OnGrabLoot(Item item)
	{
		GClass2265.Class1444 @class = new GClass2265.Class1444();
		@class.gclass2265_0 = this;
		@class.item = item;
		LocationStatisticsCollectorAbstractClass.ForeachItems(@class.item, new Action<Item, bool>(@class.method_0), false);
	}

	// Token: 0x06008FB1 RID: 36785 RVA: 0x001D83F9 File Offset: 0x001D65F9
	public void AddDoorExperience(bool breached)
	{
	}

	// Token: 0x06008FB2 RID: 36786 RVA: 0x004AC440 File Offset: 0x004AA640
	public void OnEnemyKill(DamageInfoStruct damage, EDamageType lethalDamageType, EBodyPart bodyPart, EPlayerSide playerSide, WildSpawnType role, string playerAccountId, string playerProfileId, string playerName, string groupId, int level, int killExp, float distance, int hour, List<string> targetEquipment, HealthEffects enemyEffects, List<string> zoneIds, bool isFriendly, bool isAI)
	{
		GClass1628<GClass2201> victims = this.Player_0.Profile.EftStats.Victims;
		TimeSpan time = EFTDateTimeClass.UtcNow - this.DateTime_0;
		Item weapon = damage.Weapon;
		victims.Add(new GClass2201(playerAccountId, playerProfileId, playerName, playerSide, time, level, bodyPart, (weapon != null) ? weapon.ShortName : null, lethalDamageType, distance, role));
	}

	// Token: 0x06008FB3 RID: 36787 RVA: 0x001D83FB File Offset: 0x001D65FB
	public void OnEnemyDamage(DamageInfoStruct damage, EBodyPart bodyPart, string playerProfileId, EPlayerSide playerSide, WildSpawnType role, string groupId, float fullHealth, bool isHeavyDamage, float distance, int hour, List<string> targetEquipment, HealthEffects enemyEffects, List<string> zoneIds)
	{
	}

	// Token: 0x06008FB4 RID: 36788 RVA: 0x001D83FD File Offset: 0x001D65FD
	public void OnShot(Weapon weapon, AmmoItemClass ammo)
	{
	}

	// Token: 0x06008FB5 RID: 36789 RVA: 0x001D83FF File Offset: 0x001D65FF
	public void OnInteractWithLootContainer(Item item)
	{
	}

	// Token: 0x06008FB6 RID: 36790 RVA: 0x001D8401 File Offset: 0x001D6601
	public void OnGroupMemberConnected(Inventory inventory)
	{
	}

	// Token: 0x040078CC RID: 30924
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040078CD RID: 30925
	[NonSerialized]
	public Player Player_0;

	// Token: 0x040078CE RID: 30926
	[NonSerialized]
	public HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x040078CF RID: 30927
	[NonSerialized]
	public DateTime DateTime_0;

	// Token: 0x02002A62 RID: 10850
	[CompilerGenerated]
	public class Class1444
	{
		// Token: 0x060129EC RID: 76268 RVA: 0x0068BCEC File Offset: 0x00689EEC
		public void method_0(Item itemInternal, bool b)
		{
			if (this.gclass2265_0.HashSet_0.Contains(itemInternal.Id))
			{
				return;
			}
			if (this.gclass2265_0.action_0 != null && !(itemInternal is AmmoItemClass))
			{
				this.gclass2265_0.action_0();
			}
			this.gclass2265_0.HashSet_0.Add(this.item.Id);
		}

		// Token: 0x0400F0C4 RID: 61636
		public GClass2265 gclass2265_0;

		// Token: 0x0400F0C5 RID: 61637
		public Item item;
	}
}
