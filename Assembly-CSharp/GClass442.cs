using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x0200025A RID: 602
public class GClass442 : ABossLogic
{
	// Token: 0x170003B0 RID: 944
	// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0017FEFC File Offset: 0x0017E0FC
	public EBossPartisanEnemyType PartisanEnemyType
	{
		get
		{
			return this.EbossPartisanEnemyType_0;
		}
	}

	// Token: 0x06000F66 RID: 3942 RVA: 0x002A6100 File Offset: 0x002A4300
	public GClass442(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
		this.Gclass25_0 = new GClass25(10f, new Action(this.method_0), false);
		this.Bool_0 = GClass856.IsTrue100(120f);
	}

	// Token: 0x06000F67 RID: 3943 RVA: 0x002A6164 File Offset: 0x002A4364
	public void method_0()
	{
		List<AIPlaceInfo> places = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places;
		this.method_4();
		GameWorld instance = Singleton<GameWorld>.Instance;
		float num = float.MaxValue;
		bool flag = false;
		if (this.BotOwner_0.Memory.HaveEnemy && Time.time - this.BotOwner_0.Memory.GoalEnemy.PersonalLastSeenTime < 30f)
		{
			return;
		}
		foreach (AIPlaceInfo aiplaceInfo in places)
		{
			AIPlaceLogicPartisan aiplaceLogicPartisan = aiplaceInfo.InfoLogicAllEnemy as AIPlaceLogicPartisan;
			if (aiplaceLogicPartisan != null)
			{
				foreach (string profileID in aiplaceLogicPartisan.IdsOfVisitedPlayers)
				{
					float sqrMagnitude = (aiplaceLogicPartisan.transform.position - this.BotOwner_0.Position).sqrMagnitude;
					Player alivePlayerByProfileID = instance.GetAlivePlayerByProfileID(profileID);
					EnemyInfo enemyInfo;
					if (alivePlayerByProfileID != null && GClass442.CanPersuit(alivePlayerByProfileID, this.BotOwner_0.Settings.FileSettings) && this.BotOwner_0.EnemiesController.EnemyInfos.TryGetValue(alivePlayerByProfileID, out enemyInfo))
					{
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
							this.AiplaceInfo_0 = aiplaceInfo;
						}
						this.BotOwner_0.BotsGroup.SetEnemyPos(alivePlayerByProfileID, alivePlayerByProfileID.Transform.position, alivePlayerByProfileID.WeaponRoot.position, EEnemyPartVisibleType.Sence);
						this.EbossPartisanEnemyType_0 = EBossPartisanEnemyType.PMCatMyZone;
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			return;
		}
		IPlayer player = null;
		IPlayer player2 = null;
		float num2 = float.MaxValue;
		player = null;
		player2 = null;
		double num3 = 3.4028234663852886E+38;
		foreach (Player player3 in instance.AllAlivePlayersList)
		{
			if (GClass442.CanPersuit(player3, this.BotOwner_0.Settings.FileSettings) && player3.Profile.Side != EPlayerSide.Savage && player3.Profile.KarmaValue < 0.5f)
			{
				float num4 = this.BotOwner_0.SDistTo(player3.Position);
				if (num4 <= 90000f && num4 < num2)
				{
					num2 = num4;
					player = player3;
				}
			}
		}
		if (player != null)
		{
			if (!this.BotOwner_0.BotsGroup.IsEnemy(player))
			{
				this.BotOwner_0.BotsGroup.AddEnemy(player, EBotEnemyCause.partisanBadKarma);
			}
			this.EbossPartisanEnemyType_0 = EBossPartisanEnemyType.BadSavage;
			this.BotOwner_0.BotsGroup.SetEnemyPos(player, player.Transform.position, player.WeaponRoot.position, EEnemyPartVisibleType.Sence);
			return;
		}
		num2 = float.MaxValue;
		player = null;
		player2 = null;
		num3 = 3.4028234663852886E+38;
		foreach (Player player4 in instance.AllAlivePlayersList)
		{
			if (GClass442.CanPersuit(player4, this.BotOwner_0.Settings.FileSettings) && player4.Profile.Side == EPlayerSide.Savage && player4.Profile.KarmaValue < 0.5f)
			{
				float num5 = this.BotOwner_0.SDistTo(player4.Position);
				if ((double)player4.Profile.KarmaValue < num3)
				{
					num3 = (double)player4.Profile.KarmaValue;
					player2 = player4;
				}
				if (num5 <= 90000f && num5 < num2)
				{
					num2 = num5;
					player = player4;
				}
			}
		}
		float float_ = this.Float_3;
		if (player2 != null && num3 < (double)float_)
		{
			if (!this.BotOwner_0.BotsGroup.IsEnemy(player2))
			{
				this.BotOwner_0.BotsGroup.AddEnemy(player2, EBotEnemyCause.partisanBadKarma);
			}
			this.Bool_1 = true;
			this.EbossPartisanEnemyType_0 = EBossPartisanEnemyType.ZeroSavage;
			this.BotOwner_0.BotsGroup.SetEnemyPos(player2, player2.Transform.position, player2.WeaponRoot.position, EEnemyPartVisibleType.Sence);
			return;
		}
		if (player != null)
		{
			if (!this.BotOwner_0.BotsGroup.IsEnemy(player))
			{
				this.BotOwner_0.BotsGroup.AddEnemy(player, EBotEnemyCause.partisanBadKarma);
			}
			this.EbossPartisanEnemyType_0 = EBossPartisanEnemyType.BadSavage;
			this.BotOwner_0.BotsGroup.SetEnemyPos(player, player.Transform.position, player.WeaponRoot.position, EEnemyPartVisibleType.Sence);
		}
	}

	// Token: 0x06000F68 RID: 3944 RVA: 0x0017FF04 File Offset: 0x0017E104
	public static bool CanPersuit(IPlayer player, BotSettingsComponents bot)
	{
		return !player.IsAI || (bot != null && bot.Mind.ENEMY_BOT_TYPES.Contains(player.Profile.Info.Settings.Role));
	}

	// Token: 0x06000F69 RID: 3945 RVA: 0x0017FF3F File Offset: 0x0017E13F
	public override void SetPatrolMode()
	{
	}

	// Token: 0x06000F6A RID: 3946 RVA: 0x002A6640 File Offset: 0x002A4840
	public override void Activate()
	{
		Singleton<BotEventHandler>.Instance.OnPlantTripwire += this.method_5;
		Singleton<BotEventHandler>.Instance.OnTripwireChangeState += this.method_3;
		this.BotOwner_0.WeaponManager.Melee.OnEnemyHitted += this.method_1;
		bool haveMelee = this.BotOwner_0.WeaponManager.Melee.HaveMelee;
	}

	// Token: 0x06000F6B RID: 3947 RVA: 0x0017FF41 File Offset: 0x0017E141
	public void method_1(BotOwner arg1, Player target)
	{
		this.method_2(target, false);
	}

	// Token: 0x06000F6C RID: 3948 RVA: 0x002A66B0 File Offset: 0x002A48B0
	public void method_2(Player player, bool lethal)
	{
		if (player == null)
		{
			return;
		}
		if (Time.time - this.Float_4 < 1f)
		{
			return;
		}
		BodyPartCollider bodyPartCollider = player.GetPlayer.PlayerBones.BodyPartColliders.FirstOrDefault(new Func<BodyPartCollider, bool>(GClass442.Class172.class172_0.method_0));
		if (bodyPartCollider == null)
		{
			bodyPartCollider = player.GetPlayer.PlayerBones.BodyPartColliders.FirstOrDefault<BodyPartCollider>();
		}
		if (bodyPartCollider == null)
		{
			return;
		}
		AmmoTemplate currentAmmoTemplate = this.BotOwner_0.WeaponManager.CurrentWeapon.CurrentAmmoTemplate;
		if (currentAmmoTemplate == null)
		{
			return;
		}
		this.Float_4 = Time.time;
		DamageInfoStruct damageInfo = new DamageInfoStruct
		{
			DamageType = EDamageType.Undefined,
			Damage = 20f,
			ArmorDamage = (float)currentAmmoTemplate.ArmorDamage / 100f,
			StaminaBurnRate = currentAmmoTemplate.StaminaBurnPerDamage,
			PenetrationPower = (float)(lethal ? 100 : currentAmmoTemplate.PenetrationPower),
			Direction = UnityEngine.Random.onUnitSphere,
			HitCollider = bodyPartCollider.Collider,
			HitNormal = Vector3.zero,
			HitPoint = bodyPartCollider.Collider.transform.position,
			HittedBallisticCollider = bodyPartCollider,
			Player = Singleton<GameWorld>.Instance.GetEverExistedBridgeByProfileID(this.BotOwner_0.GetPlayer.ProfileId),
			IsForwardHit = true
		};
		bodyPartCollider.ApplyHit(damageInfo, ShotIdStruct.EMPTY_SHOT_ID);
	}

	// Token: 0x06000F6D RID: 3949 RVA: 0x002A682C File Offset: 0x002A4A2C
	public void method_3(TripwireSynchronizableObject obj)
	{
		if (obj.TripwireState == ETripwireState.Active && obj.PlacerPlayerId.Equals(this.BotOwner_0.GetPlayer.Profile.ProfileId))
		{
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.Mine, true, null);
		}
	}

	// Token: 0x06000F6E RID: 3950 RVA: 0x002A6888 File Offset: 0x002A4A88
	public void method_4()
	{
		if (this.Bool_3)
		{
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		this.Bool_3 = true;
		List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
		List<AIMinePoint> minesForRewarm = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIMinesPositions.MinesForRewarm;
		List<AIMinePoint> mines = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIMinesPositions.Mines;
		int num = 0;
		foreach (AIMinePoint aiminePoint in minesForRewarm)
		{
			if (num > 20)
			{
				break;
			}
			if ((aiminePoint.Position - goalEnemy.CurrPosition).sqrMagnitude <= 2500f)
			{
				bool flag = true;
				using (List<Player>.Enumerator enumerator2 = allAlivePlayersList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Player player = enumerator2.Current;
						if (!player.IsAI && (aiminePoint.Position - player.Position).sqrMagnitude < 81f)
						{
							flag = false;
							break;
						}
					}
					goto IL_138;
				}
				IL_122:
				this.List_0.Add(aiminePoint);
				num++;
				continue;
				IL_138:
				if (flag)
				{
					goto IL_122;
				}
			}
		}
	}

	// Token: 0x06000F6F RID: 3951 RVA: 0x002A6A04 File Offset: 0x002A4C04
	public override void BossLogicUpdate()
	{
		this.Gclass25_0.Update();
		if (this.List_0.Count > 0)
		{
			AIMinePoint aiminePoint = this.List_0[0];
			this.List_0.Remove(aiminePoint);
			this.BotOwner_0.MinesData.PlantHereNow(aiminePoint);
			return;
		}
	}

	// Token: 0x06000F70 RID: 3952 RVA: 0x002A6A58 File Offset: 0x002A4C58
	public override void Dispose()
	{
		this.BotOwner_0.WeaponManager.Melee.OnEnemyHitted -= this.method_1;
		Singleton<BotEventHandler>.Instance.OnPlantTripwire -= this.method_5;
		Singleton<BotEventHandler>.Instance.OnTripwireChangeState -= this.method_3;
	}

	// Token: 0x06000F71 RID: 3953 RVA: 0x0017FF4B File Offset: 0x0017E14B
	public void method_5(TripwireSynchronizableObject throwweap, Vector3 position)
	{
	}

	// Token: 0x06000F72 RID: 3954 RVA: 0x0017FF4D File Offset: 0x0017E14D
	public int EnemiesAtClosestsZone()
	{
		if (this.AiplaceInfo_0 == null)
		{
			return 0;
		}
		return this.AiplaceInfo_0.GetCount();
	}

	// Token: 0x04000CDE RID: 3294
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000CDF RID: 3295
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x04000CE0 RID: 3296
	[NonSerialized]
	public AIPlaceInfo AiplaceInfo_0;

	// Token: 0x04000CE1 RID: 3297
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000CE2 RID: 3298
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04000CE3 RID: 3299
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04000CE4 RID: 3300
	[NonSerialized]
	public const float Float_1 = 90000f;

	// Token: 0x04000CE5 RID: 3301
	[NonSerialized]
	public const float Float_2 = 120f;

	// Token: 0x04000CE6 RID: 3302
	public const float SAVAGA_KARMRA_TO_SEARCH = 0.5f;

	// Token: 0x04000CE7 RID: 3303
	[NonSerialized]
	public float Float_3 = 0.05f;

	// Token: 0x04000CE8 RID: 3304
	[NonSerialized]
	public float Float_4 = 0.05f;

	// Token: 0x04000CE9 RID: 3305
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04000CEA RID: 3306
	[NonSerialized]
	public const int Int_0 = 20;

	// Token: 0x04000CEB RID: 3307
	[NonSerialized]
	public const int Int_1 = 20;

	// Token: 0x04000CEC RID: 3308
	[NonSerialized]
	public const float Float_5 = 2500f;

	// Token: 0x04000CED RID: 3309
	public const float SDIST_SAFE_PREWARM = 81f;

	// Token: 0x04000CEE RID: 3310
	public const float MINES_RADIUS = 50f;

	// Token: 0x04000CEF RID: 3311
	[NonSerialized]
	public List<AIMinePoint> List_0 = new List<AIMinePoint>();

	// Token: 0x04000CF0 RID: 3312
	[NonSerialized]
	public EBossPartisanEnemyType EbossPartisanEnemyType_0;

	// Token: 0x0200225F RID: 8799
	[CompilerGenerated]
	[Serializable]
	public class Class172
	{
		// Token: 0x06010E26 RID: 69158 RVA: 0x0022F9E4 File Offset: 0x0022DBE4
		public bool method_0(BodyPartCollider x)
		{
			return x.BodyPartType == EBodyPart.Head;
		}

		// Token: 0x0400D087 RID: 53383
		public static readonly GClass442.Class172 class172_0 = new GClass442.Class172();

		// Token: 0x0400D088 RID: 53384
		public static Func<BodyPartCollider, bool> func_0;
	}
}
