using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200024F RID: 591
public class GClass430 : ABossLogic, GInterface8
{
	// Token: 0x17000394 RID: 916
	// (get) Token: 0x06000E9D RID: 3741 RVA: 0x0017F77F File Offset: 0x0017D97F
	public bool IsHitted
	{
		get
		{
			return Time.time - this._lastTimeHit < 10f;
		}
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x0017F794 File Offset: 0x0017D994
	public GClass430(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
		this.Float_8 = GClass856.GreateRandom(5f);
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x0017F7B9 File Offset: 0x0017D9B9
	public void StartMoveToAttackPoint(int id)
	{
		this.Float_9 = Time.time;
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x002A2884 File Offset: 0x002A0A84
	public bool CanStartMoveToAttackPoint(BotOwner askingBot)
	{
		float num = Time.time - this.Float_10;
		float num2 = Time.time - this.Float_9;
		return num > 0.5f && num2 > this.Float_8;
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x002A28BC File Offset: 0x002A0ABC
	public override void Activate()
	{
		this.BotOwner_0.Memory.OnBulletNear += this.method_3;
		this.BotOwner_0.GetPlayer.BeingHitAction += this.method_0;
		this.BotOwner_0.Memory.OnGoalEnemyChanged += this.method_1;
		foreach (BotOwner botOwner in this.BotOwner_0.Boss.Followers)
		{
			botOwner.Memory.OnBulletNear += this.method_3;
		}
		this.BotOwner_0.Boss.OnFollowerStatusChange += this.method_4;
		this.BotOwner_0.BotsController.Bots.OnBotAdd += this.method_2;
		foreach (BotOwner bot in this.BotOwner_0.BotsController.Bots.BotOwners)
		{
			this.method_2(bot);
		}
		Singleton<BotEventHandler>.Instance.AnyEvent("BossBoarBorn");
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x0017F7C6 File Offset: 0x0017D9C6
	public override void BossLogicUpdate()
	{
		this.method_5();
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x002A2A14 File Offset: 0x002A0C14
	public override void SetPatrolMode()
	{
		PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.bossCoverScouts, this.BotOwner_0.SpawnProfileData);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossCoverScouts, pointChooser);
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x0017F7CE File Offset: 0x0017D9CE
	public bool WantSuppress()
	{
		return this.Float_11 > Time.time;
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x0017F7DD File Offset: 0x0017D9DD
	public void SetWantSuppress()
	{
		if (this.Float_12 > Time.time)
		{
			return;
		}
		this.Float_12 = Time.time + 15f;
		this.Float_11 = Time.time + 5f;
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x0017F80F File Offset: 0x0017DA0F
	public void ReportEnemy(IPlayer enemy, Vector3 enemypos, EEnemyPartVisibleType visibleType)
	{
		this.BotOwner_0.BotsGroup.SetEnemyPos(enemy, enemy.Transform.position, enemy.WeaponRoot.position, visibleType);
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x0017F839 File Offset: 0x0017DA39
	public void method_0(DamageInfoStruct arg1, EBodyPart arg2, float arg3)
	{
		this._lastTimeHit = Time.time;
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x0017F846 File Offset: 0x0017DA46
	public void method_1(BotOwner obj)
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			if (this.Float_10 < 0f)
			{
				this.Float_10 = Time.time;
				return;
			}
		}
		else
		{
			this.Float_10 = -1f;
		}
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x002A2A4C File Offset: 0x002A0C4C
	public void method_2(BotOwner bot)
	{
		GClass430.Class163 @class = new GClass430.Class163();
		@class.bot = bot;
		@class.gclass430_0 = this;
		if (@class.bot.BotsGroup.BotZone != this.BotOwner_0.BotsGroup.BotZone)
		{
			return;
		}
		if (@class.bot.Settings.FileSettings.Mind.MAY_BE_CALLED_FOR_HELP)
		{
			this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 5f, new Action(@class.method_0));
		}
	}

	// Token: 0x06000EAA RID: 3754 RVA: 0x002A2ADC File Offset: 0x002A0CDC
	public void method_3(BotOwner bot, IPlayer source)
	{
		GClass430.Class164 @class = new GClass430.Class164();
		if ((source.Position - bot.Position).sqrMagnitude < 6400f)
		{
			return;
		}
		if (this.Float_6 > Time.time)
		{
			return;
		}
		@class.posToSuppress = source.Position;
		foreach (BotOwner botOwner in this.BotOwner_0.Boss.Followers)
		{
			BotSuppressStationary suppressStationary = botOwner.SuppressStationary;
			Func<Vector3> targetGetter;
			if ((targetGetter = @class.func_0) == null)
			{
				targetGetter = (@class.func_0 = new Func<Vector3>(@class.method_0));
			}
			suppressStationary.SetTargetGetter(targetGetter);
		}
	}

	// Token: 0x06000EAB RID: 3755 RVA: 0x0017F87E File Offset: 0x0017DA7E
	public void method_4(BotOwner follower, FollowerStatusChange status)
	{
		if (status == FollowerStatusChange.Add)
		{
			follower.Memory.OnBulletNear += this.method_3;
			return;
		}
		if (status != FollowerStatusChange.Remove)
		{
			return;
		}
		follower.Memory.OnBulletNear -= this.method_3;
	}

	// Token: 0x06000EAC RID: 3756 RVA: 0x002A2B9C File Offset: 0x002A0D9C
	public void method_5()
	{
		if (this.Float_7 > Time.time)
		{
			return;
		}
		this.Float_7 = Time.time + 4f;
		float num = float.MinValue;
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			return;
		}
		int num2 = 0;
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			if (Time.time - keyValuePair.Value.GroupInfo.EnemyLastSeenTimeReal < 15f)
			{
				num2++;
			}
		}
		if (num2 < 2)
		{
			return;
		}
		BotOwner botOwner = null;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner2 = this.BotOwner_0.BotsGroup.Member(i);
			if (botOwner2.Memory.HaveEnemy)
			{
				float distance = botOwner2.Memory.GoalEnemy.Distance;
				if (distance > num)
				{
					num = distance;
					botOwner = botOwner2;
				}
			}
		}
		if (botOwner == null)
		{
			return;
		}
		if (!botOwner.Memory.IsInCover)
		{
			return;
		}
		if (botOwner.Memory.CurCustomCoverPoint.CanIShootToEnemy)
		{
			return;
		}
		if (botOwner.Boss.IamBoss)
		{
			return;
		}
		if (!this.method_6(botOwner))
		{
			return;
		}
		Vector3 vector = -botOwner.Memory.GoalEnemy.Direction;
		Vector3 vector2 = botOwner.Position + Vector3.up;
		float num3 = 2f;
		if (!Physics.Raycast(vector2, vector, num3, this.BotOwner_0.LookSensor.Mask))
		{
			Vector3 placeToThrow = vector2 + GClass855.NormalizeFastSelf(vector) * num3;
			GClass601 gclass;
			if (this.BotOwner_0.BotRequestController.TryActivateThrowGrenadeRequest(placeToThrow, new ThrowWeapType?(ThrowWeapType.smoke_grenade), out gclass))
			{
				gclass.AddPossibleExecutors(botOwner);
				this.Float_7 = Time.time + 60f;
			}
		}
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x0017F8B8 File Offset: 0x0017DAB8
	public bool method_6(BotOwner mem)
	{
		return mem.WeaponManager.Grenades.HaveGrenadeOfType(ThrowWeapType.smoke_grenade);
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x002A2D98 File Offset: 0x002A0F98
	public override void Dispose()
	{
		this.BotOwner_0.Memory.OnBulletNear -= this.method_3;
		this.BotOwner_0.GetPlayer.BeingHitAction -= this.method_0;
		this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_1;
		foreach (BotOwner botOwner in this.BotOwner_0.Boss.Followers)
		{
			botOwner.Memory.OnBulletNear -= this.method_3;
		}
		this.BotOwner_0.BotsController.Bots.OnBotAdd -= this.method_2;
	}

	// Token: 0x04000C71 RID: 3185
	[NonSerialized]
	public const float Float_0 = 10f;

	// Token: 0x04000C72 RID: 3186
	[NonSerialized]
	public const float Float_1 = 4f;

	// Token: 0x04000C73 RID: 3187
	[NonSerialized]
	public const float Float_2 = 30f;

	// Token: 0x04000C74 RID: 3188
	[NonSerialized]
	public const string String_0 = "BossBoarBorn";

	// Token: 0x04000C75 RID: 3189
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x04000C76 RID: 3190
	[NonSerialized]
	public const float Float_3 = 5f;

	// Token: 0x04000C77 RID: 3191
	[NonSerialized]
	public const float Float_4 = 5f;

	// Token: 0x04000C78 RID: 3192
	[NonSerialized]
	public const float Float_5 = 6400f;

	// Token: 0x04000C79 RID: 3193
	public float _lastTimeHit;

	// Token: 0x04000C7A RID: 3194
	[NonSerialized]
	public float Float_6;

	// Token: 0x04000C7B RID: 3195
	[NonSerialized]
	public float Float_7;

	// Token: 0x04000C7C RID: 3196
	[NonSerialized]
	public float Float_8;

	// Token: 0x04000C7D RID: 3197
	[NonSerialized]
	public float Float_9;

	// Token: 0x04000C7E RID: 3198
	[NonSerialized]
	public float Float_10 = -1f;

	// Token: 0x04000C7F RID: 3199
	[NonSerialized]
	public float Float_11;

	// Token: 0x04000C80 RID: 3200
	[NonSerialized]
	public float Float_12;

	// Token: 0x02002256 RID: 8790
	[CompilerGenerated]
	public class Class163
	{
		// Token: 0x06010E0B RID: 69131 RVA: 0x0022F839 File Offset: 0x0022DA39
		public void method_0()
		{
			this.bot.CalledData.TryCall(new CallEnemyTargetInfo(), this.gclass430_0.BotOwner_0, false);
		}

		// Token: 0x0400D071 RID: 53361
		public BotOwner bot;

		// Token: 0x0400D072 RID: 53362
		public GClass430 gclass430_0;
	}

	// Token: 0x02002257 RID: 8791
	[CompilerGenerated]
	public class Class164
	{
		// Token: 0x06010E0D RID: 69133 RVA: 0x0022F865 File Offset: 0x0022DA65
		public Vector3 method_0()
		{
			return this.posToSuppress;
		}

		// Token: 0x0400D073 RID: 53363
		public Vector3 posToSuppress;

		// Token: 0x0400D074 RID: 53364
		public Func<Vector3> func_0;
	}
}
