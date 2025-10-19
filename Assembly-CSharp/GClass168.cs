using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000367 RID: 871
public abstract class GClass168 : GClass167
{
	// Token: 0x170004D3 RID: 1235
	// (get) Token: 0x06001C87 RID: 7303 RVA: 0x00189CBF File Offset: 0x00187EBF
	// (set) Token: 0x06001C88 RID: 7304 RVA: 0x00189CC7 File Offset: 0x00187EC7
	public new int? Nullable_0 { get; set; }

	// Token: 0x170004D4 RID: 1236
	// (get) Token: 0x06001C89 RID: 7305 RVA: 0x00189CD0 File Offset: 0x00187ED0
	public float SECONDS_CAN_TELERORT
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_TELEPORT_CAN_SECONDS_FROM_START;
		}
	}

	// Token: 0x06001C8A RID: 7306 RVA: 0x002E6CDC File Offset: 0x002E4EDC
	public GClass168(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.ShootData.OnTriggerPressed += this.method_17;
		List<AIPlaceInfo> places = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places;
		if (bot.Boss.IamBoss)
		{
			using (List<AIPlaceInfo>.Enumerator enumerator = places.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AIPlaceInfo aiplaceInfo = enumerator.Current;
					AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicZryachiy;
					if (aiplaceInfoLogicZryachiy != null && aiplaceInfoLogicZryachiy.BossPositions && aiplaceInfoLogicZryachiy.CanTakeBy(this.BotOwner_0))
					{
						this.method_18(aiplaceInfoLogicZryachiy, aiplaceInfo);
						break;
					}
				}
				return;
			}
		}
		foreach (AIPlaceInfo aiplaceInfo2 in places)
		{
			AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy2 = aiplaceInfo2.InfoLogicAllEnemy as AIPlaceInfoLogicZryachiy;
			if (aiplaceInfoLogicZryachiy2 != null && aiplaceInfoLogicZryachiy2.FollowersPositions && aiplaceInfoLogicZryachiy2.CanTakeBy(this.BotOwner_0))
			{
				this.method_18(aiplaceInfoLogicZryachiy2, aiplaceInfo2);
				break;
			}
		}
	}

	// Token: 0x06001C8B RID: 7307 RVA: 0x00189CEC File Offset: 0x00187EEC
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		data.PlaceInfo = this.Nullable_0;
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001C8C RID: 7308 RVA: 0x002E6E2C File Offset: 0x002E502C
	public void method_14(Player player, bool lethal)
	{
		if (player == null)
		{
			return;
		}
		BodyPartCollider bodyPartCollider = player.GetPlayer.PlayerBones.BodyPartColliders.FirstOrDefault(new Func<BodyPartCollider, bool>(GClass168.Class228.class228_0.method_0));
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
		DamageInfoStruct damageInfo = new DamageInfoStruct
		{
			DamageType = EDamageType.Bullet,
			Damage = (float)currentAmmoTemplate.Damage,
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

	// Token: 0x06001C8D RID: 7309 RVA: 0x002E6F90 File Offset: 0x002E5190
	public bool method_15()
	{
		float boss_ZRYACHIY_MIN_DIST_TO_TELEPORT = this.BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_MIN_DIST_TO_TELEPORT;
		IEnumerable<IPlayer> players = this.BotOwner_0.BotsGroup.BotGame.BotsController.Players;
		float num = boss_ZRYACHIY_MIN_DIST_TO_TELEPORT * boss_ZRYACHIY_MIN_DIST_TO_TELEPORT;
		foreach (IPlayer player in players)
		{
			if (!player.IsAI && (player.Position - this.BotOwner_0.Position).sqrMagnitude < num)
			{
				return false;
			}
		}
		if (this.BotOwner_0.BotFollower.HaveBoss)
		{
			if (Time.time - this.BotOwner_0.BotFollower.BossToFollow.Player().AIData.BotOwner.ActivateTime > this.SECONDS_CAN_TELERORT)
			{
				return false;
			}
			EnemyInfo enemyInfo = this.BotOwner_0.BotFollower.BossToFollow.CurEnemy();
			return enemyInfo == null || enemyInfo.Distance >= boss_ZRYACHIY_MIN_DIST_TO_TELEPORT || !this.method_16();
		}
		else
		{
			if (!this.BotOwner_0.Boss.IamBoss)
			{
				return false;
			}
			if (Time.time - this.BotOwner_0.ActivateTime > this.SECONDS_CAN_TELERORT)
			{
				return false;
			}
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			return goalEnemy == null || goalEnemy.Distance >= boss_ZRYACHIY_MIN_DIST_TO_TELEPORT || !this.method_16();
		}
		bool result;
		return result;
	}

	// Token: 0x170004D5 RID: 1237
	// (get) Token: 0x06001C8E RID: 7310 RVA: 0x00189D03 File Offset: 0x00187F03
	public float Single_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_POSSIBLE_FOG;
		}
	}

	// Token: 0x06001C8F RID: 7311 RVA: 0x00189D1F File Offset: 0x00187F1F
	public bool method_16()
	{
		return this.BotOwner_0.BotsGroup.BotGame.WeatherCurve.Fog >= this.Single_0;
	}

	// Token: 0x06001C90 RID: 7312 RVA: 0x002E7114 File Offset: 0x002E5314
	public void method_17()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		if (goalEnemy.Distance < 4f)
		{
			return;
		}
		int id = goalEnemy.Person.Id;
		int num = 1;
		if (this.Dictionary_0.ContainsKey(id))
		{
			num = this.Dictionary_0[id] + 1;
			this.Dictionary_0[id] = num;
		}
		else
		{
			this.Dictionary_0.Add(id, num);
		}
		if (num > 4)
		{
			this.method_14(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(goalEnemy.Person.ProfileId), true);
		}
	}

	// Token: 0x06001C91 RID: 7313 RVA: 0x002E71B0 File Offset: 0x002E53B0
	public override void Dispose()
	{
		this.BotOwner_0.ShootData.OnTriggerPressed -= this.method_17;
		if (this.AiplaceInfoLogicZryachiy_0 != null)
		{
			this.AiplaceInfoLogicZryachiy_0.ReleaseBy(this.BotOwner_0);
		}
		base.Dispose();
	}

	// Token: 0x06001C92 RID: 7314 RVA: 0x00189D46 File Offset: 0x00187F46
	[CompilerGenerated]
	public bool method_18(AIPlaceInfoLogicZryachiy infoLogicZryachiy, AIPlaceInfo aiPlaceInfo)
	{
		this.AiplaceInfoLogicZryachiy_0 = infoLogicZryachiy;
		infoLogicZryachiy.TakeBy(this.BotOwner_0);
		this.Nullable_0 = new int?(aiPlaceInfo.AreaId);
		return true;
	}

	// Token: 0x04001396 RID: 5014
	[NonSerialized]
	public const int Int_1 = 4;

	// Token: 0x04001397 RID: 5015
	[NonSerialized]
	public const int Int_2 = 4;

	// Token: 0x04001398 RID: 5016
	[NonSerialized]
	public AIPlaceInfoLogicZryachiy AiplaceInfoLogicZryachiy_0;

	// Token: 0x04001399 RID: 5017
	[NonSerialized]
	public Dictionary<int, int> Dictionary_0 = new Dictionary<int, int>();

	// Token: 0x0400139A RID: 5018
	[CompilerGenerated]
	[NonSerialized]
	public int? Nullable_1;

	// Token: 0x020022A4 RID: 8868
	[CompilerGenerated]
	[Serializable]
	public class Class228
	{
		// Token: 0x06010EBA RID: 69306 RVA: 0x0023013F File Offset: 0x0022E33F
		public bool method_0(BodyPartCollider x)
		{
			return x.BodyPartType == EBodyPart.Head;
		}

		// Token: 0x0400D147 RID: 53575
		public static readonly GClass168.Class228 class228_0 = new GClass168.Class228();

		// Token: 0x0400D148 RID: 53576
		public static Func<BodyPartCollider, bool> func_0;
	}
}
