using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000384 RID: 900
public class ExUsecBrainClass : GClass326
{
	// Token: 0x170004DC RID: 1244
	// (get) Token: 0x06001D2A RID: 7466 RVA: 0x0018A42B File Offset: 0x0018862B
	public AbstractSuppressStationary AbstractSuppressStationary_0
	{
		get
		{
			return this.Owner.SuppressStationary.CurUsingLogic;
		}
	}

	// Token: 0x06001D2B RID: 7467 RVA: 0x002E95F8 File Offset: 0x002E77F8
	public ExUsecBrainClass(BotOwner owner) : base(owner)
	{
		this.Bool_0 = false;
		base.method_6();
		if (this.Owner.WeaponManager.Stationary.TryFindClosests(this.Owner.Position, true, out this.StationaryWeaponLink_0))
		{
			this.Bool_0 = true;
			this.Bool_1 = true;
			this.Owner.GetPlayer.BeingHitAction += this.method_26;
			BotHearingSensor hearingSensor = this.Owner.HearingSensor;
			hearingSensor.OnEnemySounHearded = (GDelegate7)Delegate.Combine(hearingSensor.OnEnemySounHearded, new GDelegate7(this.method_18));
			this.Bool_2 = this.StationaryWeaponLink_0.IsGrenade();
			this.Bool_3 = true;
		}
		if (Singleton<BotEventHandler>.Instantiated)
		{
			Singleton<BotEventHandler>.Instance.OnBeingHit += this.method_17;
		}
		this.method_11();
		GClass48 layer = new GClass48(owner, 100);
		base.method_0(5, layer, true);
		GClass88 layer2 = new GClass88(owner, 95);
		base.method_0(17, layer2, false);
		GClass83 layer3 = new GClass83(owner, 80);
		base.method_0(15, layer3, true);
		GClass81 layer4 = new GClass81(owner, 75);
		base.method_0(10, layer4, this.Bool_0);
		GClass118 layer5 = new GClass118(owner, 73);
		base.method_0(11, layer5, true);
		GClass84 layer6 = new GClass84(owner, 70);
		base.method_0(9, layer6, true);
		GClass166 layer7 = new GClass166(owner, 65);
		base.method_0(12, layer7, true);
		GClass142 layer8 = new GClass142(owner, 60);
		base.method_0(1, layer8, true);
		GClass39 layer9 = new GClass39(owner, 50);
		base.method_0(6, layer9, true);
		GClass139 layer10 = new GClass139(owner, 30);
		base.method_0(4, layer10, true);
		Class99 layer11 = new Class99(owner, 9, false);
		base.method_0(3, layer11, true);
		GClass132 layer12 = new GClass132(owner, 3);
		base.method_0(8, layer12, true);
		GClass86 layer13 = new GClass86(owner, 2);
		base.method_0(7, layer13, true);
		GClass133 layer14 = new GClass133(owner, 0);
		base.method_0(2, layer14, true);
	}

	// Token: 0x06001D2C RID: 7468 RVA: 0x0018A43D File Offset: 0x0018863D
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 85, 45, 86, 27, -1);
	}

	// Token: 0x06001D2D RID: 7469 RVA: 0x0018A44E File Offset: 0x0018864E
	public override void ManualUpdate()
	{
		base.ManualUpdate();
		this.method_16();
		this.method_19();
		this.method_23();
		this.method_20();
	}

	// Token: 0x06001D2E RID: 7470 RVA: 0x0018A46E File Offset: 0x0018866E
	public override string ShortName()
	{
		return "ExUsec";
	}

	// Token: 0x06001D2F RID: 7471 RVA: 0x002E9808 File Offset: 0x002E7A08
	public void method_11()
	{
		foreach (AIPlaceInfo aiplaceInfo in this.Owner.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places)
		{
			if (aiplaceInfo.IsInside)
			{
				AIPlaceInfoLogicExUsecAttack aiplaceInfoLogicExUsecAttack = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicExUsecAttack;
				if (aiplaceInfoLogicExUsecAttack != null && aiplaceInfoLogicExUsecAttack.ConnectedZone != null && aiplaceInfoLogicExUsecAttack.ConnectedZone.NameZone.Equals(this.Owner.BotsGroup.BotZone.NameZone))
				{
					aiplaceInfo.OnPlayerEnter += this.method_15;
					aiplaceInfo.OnPlayerExit += this.method_13;
				}
			}
		}
		this.Owner.BotsGroup.OnEnemyRemove += this.method_12;
	}

	// Token: 0x06001D30 RID: 7472 RVA: 0x0018A475 File Offset: 0x00188675
	public void method_12(IPlayer obj)
	{
		this.method_14(obj);
	}

	// Token: 0x06001D31 RID: 7473 RVA: 0x0018A47E File Offset: 0x0018867E
	public void method_13(Player obj)
	{
		this.method_14(obj);
	}

	// Token: 0x06001D32 RID: 7474 RVA: 0x0018A487 File Offset: 0x00188687
	public void method_14(IPlayer person)
	{
		this.HashSet_1.Remove(person);
		if (this.HashSet_1.Count == 0)
		{
			this.Bool_4 = true;
			this.Float_9 = Time.time + 15f;
		}
	}

	// Token: 0x06001D33 RID: 7475 RVA: 0x002E9904 File Offset: 0x002E7B04
	public void method_15(Player obj)
	{
		if (!obj.AIData.IsAI)
		{
			this.Bool_4 = false;
			this.HashSet_1.Add(obj);
			base.method_1(17);
			CallEnemyTargetInfo trg = new CallEnemyTargetInfo(obj.Position, obj.AIData.EnvironmentId);
			this.Owner.CalledData.TryCall(trg, this.Owner, true);
			UnityEngine.Debug.DrawRay(obj.Position, Vector3.up * 100f, Color.yellow, 3f);
			this.Bool_5 = true;
			EnemyInfo enemyInfo;
			if (this.Owner.EnemiesController.EnemyInfos.TryGetValue(obj, out enemyInfo))
			{
				enemyInfo.SetVisible(true);
			}
		}
	}

	// Token: 0x06001D34 RID: 7476 RVA: 0x0018A4BB File Offset: 0x001886BB
	public void method_16()
	{
		if (!this.Bool_4)
		{
			return;
		}
		if (this.Float_9 < Time.time)
		{
			this.Bool_4 = false;
			base.method_3(17);
			this.Bool_5 = false;
		}
	}

	// Token: 0x06001D35 RID: 7477 RVA: 0x002E99BC File Offset: 0x002E7BBC
	public void method_17(DamageInfoStruct damageinfo, Player victim)
	{
		IPlayerOwner player = damageinfo.Player;
		if (player == null)
		{
			return;
		}
		if (victim.IsAI && victim.Profile.Info.Settings.Role == WildSpawnType.exUsec)
		{
			this.Owner.BotsGroup.CheckAndAddEnemy(player.iPlayer, true);
			return;
		}
		if (this.Owner.BotsController.BotTradersServices.LighthouseKeeperServices.IsPlayerExUsecFriendly(player.iPlayer))
		{
			return;
		}
		if (victim.Profile.Side == EPlayerSide.Usec && player.iPlayer.Profile.Side != EPlayerSide.Usec)
		{
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.iPlayer.ProfileId);
			if (!player.AIData.IsAI || (alivePlayerByProfileID != null && alivePlayerByProfileID.Profile.Info.Settings.Role == WildSpawnType.assault))
			{
				if ((victim.Position - this.Owner.Position).sqrMagnitude < 2500f)
				{
					this.Owner.BotsGroup.CheckAndAddEnemy(player.iPlayer, true);
					return;
				}
				if ((player.iPlayer.Position - this.Owner.Position).sqrMagnitude < 2500f)
				{
					this.Owner.BotsGroup.CheckAndAddEnemy(player.iPlayer, true);
				}
			}
		}
	}

	// Token: 0x06001D36 RID: 7478 RVA: 0x0018A4E9 File Offset: 0x001886E9
	public void method_18(Vector3 pos, float dist, AISoundType type)
	{
		if (dist < 10f)
		{
			this.method_25();
		}
	}

	// Token: 0x06001D37 RID: 7479 RVA: 0x002E9B28 File Offset: 0x002E7D28
	public void method_19()
	{
		EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.IsVisible)
		{
			float num = Time.time - goalEnemy.LastChangeVisionTime;
			if (goalEnemy.Distance < 50f && num > 3f)
			{
				this.method_24(false);
			}
			return;
		}
	}

	// Token: 0x06001D38 RID: 7480 RVA: 0x0018A4F9 File Offset: 0x001886F9
	public void method_20()
	{
		if (!this.Bool_3)
		{
			return;
		}
		if (this.Float_8 < Time.time)
		{
			this.Float_8 = Time.time + 7f;
			if (this.Bool_2)
			{
				this.method_22();
				return;
			}
			this.method_21();
		}
	}

	// Token: 0x06001D39 RID: 7481 RVA: 0x002E9B7C File Offset: 0x002E7D7C
	public void method_21()
	{
		ExUsecBrainClass.Class233 @class = new ExUsecBrainClass.Class233();
		@class.enemy = this.Owner.Memory.GoalEnemy;
		if (@class.enemy == null || @class.enemy.CanShoot)
		{
			return;
		}
		if (this.AbstractSuppressStationary_0.IsReady())
		{
			return;
		}
		if (!this.AbstractSuppressStationary_0.IsAtSector(@class.enemy.CurrPosition))
		{
			return;
		}
		float num = Time.time - @class.enemy.PersonalLastSeenTime;
		if (num < 7f && num > 3f)
		{
			this.AbstractSuppressStationary_0.SetPeriod(2f);
			this.Owner.SuppressStationary.SetTargetGetter(new Func<Vector3>(@class.method_0));
		}
	}

	// Token: 0x06001D3A RID: 7482 RVA: 0x002E9C34 File Offset: 0x002E7E34
	public void method_22()
	{
		EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.CanShoot)
		{
			return;
		}
		if (this.AbstractSuppressStationary_0.IsReady())
		{
			return;
		}
		using (Dictionary<IPlayer, EnemyInfo>.Enumerator enumerator = this.Owner.EnemiesController.EnemyInfos.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ExUsecBrainClass.Class234 @class = new ExUsecBrainClass.Class234();
				@class.enemyInfo = enumerator.Current;
				if (@class.enemyInfo.Value.Distance <= 250f)
				{
					IAIData aidata = @class.enemyInfo.Value.Person.AIData;
					if (!(aidata.PlaceInfo == null) && aidata.PlaceInfo.AtrZone)
					{
						Vector3 currPosition = @class.enemyInfo.Value.CurrPosition;
						if (this.AbstractSuppressStationary_0.CanStartSuppressAt(currPosition))
						{
							this.AbstractSuppressStationary_0.SetPeriod(10f);
							this.Owner.SuppressStationary.SetTargetGetter(new Func<Vector3>(@class.method_0), @class.enemyInfo.Value);
							break;
						}
					}
				}
			}
		}
	}

	// Token: 0x06001D3B RID: 7483 RVA: 0x002E9D68 File Offset: 0x002E7F68
	public void method_23()
	{
		if (this.Owner.Brain.LastDecision != null && this.Owner.Brain.LastDecision.Value == BotLogicDecision.warnPlayer)
		{
			this.Bool_1 = false;
			this.Float_7 = 0f;
			return;
		}
		if (this.Bool_0)
		{
			if (this.Bool_1)
			{
				return;
			}
			float num = Time.time - this.Float_7;
			EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
			if (num > 45f && goalEnemy == null)
			{
				this.method_24(true);
				return;
			}
			if (num > 60f && !goalEnemy.IsVisible && Time.time - goalEnemy.TimeLastSeen > 60f)
			{
				this.method_24(true);
			}
		}
	}

	// Token: 0x06001D3C RID: 7484 RVA: 0x002E9E2C File Offset: 0x002E802C
	public void method_24(bool val)
	{
		if (val == this.Bool_1)
		{
			return;
		}
		this.Bool_1 = val;
		if (val)
		{
			base.method_1(10);
			if (this.Owner.WeaponManager.Stationary.CurLink == null)
			{
				if (this.StationaryWeaponLink_0.IsFree(this.Owner.Id))
				{
					this.Owner.WeaponManager.Stationary.SetTargetStationary(this.StationaryWeaponLink_0);
					return;
				}
				return;
			}
		}
		else
		{
			this.Float_7 = Time.time;
			base.method_3(10);
			this.Owner.Brain.BaseBrain.CalcActionNextFrame();
		}
	}

	// Token: 0x06001D3D RID: 7485 RVA: 0x002E9ED4 File Offset: 0x002E80D4
	public void method_25()
	{
		EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.method_24(false);
			return;
		}
		if (this.Owner.WeaponManager.Stationary != null && this.Owner.WeaponManager.Stationary.CheckeEnemyOutOfSector(goalEnemy))
		{
			this.method_24(false);
		}
	}

	// Token: 0x06001D3E RID: 7486 RVA: 0x0018A537 File Offset: 0x00188737
	public void method_26(DamageInfoStruct damageInfo, EBodyPart arg2, float arg3)
	{
		this.method_25();
	}

	// Token: 0x06001D3F RID: 7487 RVA: 0x002E9F30 File Offset: 0x002E8130
	public override void Dispose()
	{
		this.method_27();
		Singleton<BotEventHandler>.Instance.OnBeingHit -= this.method_17;
		this.Owner.GetPlayer.BeingHitAction -= this.method_26;
		BotHearingSensor hearingSensor = this.Owner.HearingSensor;
		hearingSensor.OnEnemySounHearded = (GDelegate7)Delegate.Remove(hearingSensor.OnEnemySounHearded, new GDelegate7(this.method_18));
		base.Dispose();
	}

	// Token: 0x06001D40 RID: 7488 RVA: 0x002E9FA8 File Offset: 0x002E81A8
	public void method_27()
	{
		foreach (AIPlaceInfo aiplaceInfo in this.Owner.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places)
		{
			if (aiplaceInfo.IsInside)
			{
				AIPlaceInfoLogicExUsecAttack aiplaceInfoLogicExUsecAttack = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicExUsecAttack;
				if (aiplaceInfoLogicExUsecAttack != null && aiplaceInfoLogicExUsecAttack.ConnectedZone != null && aiplaceInfoLogicExUsecAttack.ConnectedZone.NameZone.Equals(this.Owner.BotsGroup.BotZone.NameZone))
				{
					aiplaceInfo.OnPlayerEnter += this.method_15;
					aiplaceInfo.OnPlayerExit += this.method_13;
				}
			}
		}
		this.Owner.BotsGroup.OnEnemyRemove -= this.method_12;
	}

	// Token: 0x0400145A RID: 5210
	[NonSerialized]
	public const float Float_0 = 2500f;

	// Token: 0x0400145B RID: 5211
	[NonSerialized]
	public const float Float_1 = 45f;

	// Token: 0x0400145C RID: 5212
	[NonSerialized]
	public const float Float_2 = 60f;

	// Token: 0x0400145D RID: 5213
	[NonSerialized]
	public const float Float_3 = 50f;

	// Token: 0x0400145E RID: 5214
	[NonSerialized]
	public const float Float_4 = 3f;

	// Token: 0x0400145F RID: 5215
	[NonSerialized]
	public const float Float_5 = 10f;

	// Token: 0x04001460 RID: 5216
	[NonSerialized]
	public const float Float_6 = 250f;

	// Token: 0x04001461 RID: 5217
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001462 RID: 5218
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001463 RID: 5219
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001464 RID: 5220
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x04001465 RID: 5221
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x04001466 RID: 5222
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x04001467 RID: 5223
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x04001468 RID: 5224
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x04001469 RID: 5225
	[NonSerialized]
	public const int Int_8 = 9;

	// Token: 0x0400146A RID: 5226
	[NonSerialized]
	public const int Int_9 = 10;

	// Token: 0x0400146B RID: 5227
	[NonSerialized]
	public const int Int_10 = 11;

	// Token: 0x0400146C RID: 5228
	[NonSerialized]
	public const int Int_11 = 12;

	// Token: 0x0400146D RID: 5229
	[NonSerialized]
	public const int Int_12 = 13;

	// Token: 0x0400146E RID: 5230
	[NonSerialized]
	public const int Int_13 = 15;

	// Token: 0x0400146F RID: 5231
	[NonSerialized]
	public const int Int_14 = 17;

	// Token: 0x04001470 RID: 5232
	[NonSerialized]
	public float Float_7;

	// Token: 0x04001471 RID: 5233
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001472 RID: 5234
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001473 RID: 5235
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001474 RID: 5236
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04001475 RID: 5237
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04001476 RID: 5238
	[NonSerialized]
	public StationaryWeaponLink StationaryWeaponLink_0;

	// Token: 0x04001477 RID: 5239
	[NonSerialized]
	public HashSet<IPlayer> HashSet_1 = new HashSet<IPlayer>();

	// Token: 0x04001478 RID: 5240
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001479 RID: 5241
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400147A RID: 5242
	[NonSerialized]
	public float Float_9;

	// Token: 0x020022A9 RID: 8873
	[CompilerGenerated]
	public class Class233
	{
		// Token: 0x06010EC7 RID: 69319 RVA: 0x002301B1 File Offset: 0x0022E3B1
		public Vector3 method_0()
		{
			return this.enemy.CurrPosition;
		}

		// Token: 0x0400D153 RID: 53587
		public EnemyInfo enemy;
	}

	// Token: 0x020022AA RID: 8874
	[CompilerGenerated]
	public class Class234
	{
		// Token: 0x06010EC9 RID: 69321 RVA: 0x002301C6 File Offset: 0x0022E3C6
		public Vector3 method_0()
		{
			return this.enemyInfo.Value.CurrPosition;
		}

		// Token: 0x0400D154 RID: 53588
		public KeyValuePair<IPlayer, EnemyInfo> enemyInfo;
	}
}
