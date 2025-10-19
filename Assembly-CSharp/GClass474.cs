using System;
using EFT;
using UnityEngine;

// Token: 0x020003B1 RID: 945
public class GClass474 : GClass429
{
	// Token: 0x170004E8 RID: 1256
	// (get) Token: 0x06001E43 RID: 7747 RVA: 0x0018B05C File Offset: 0x0018925C
	public bool Boolean_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.MISS_AFTER_SPRINT;
		}
	}

	// Token: 0x170004E9 RID: 1257
	// (get) Token: 0x06001E44 RID: 7748 RVA: 0x0018B078 File Offset: 0x00189278
	public bool Boolean_1
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.MISS_TO_HEAD;
		}
	}

	// Token: 0x170004EA RID: 1258
	// (get) Token: 0x06001E45 RID: 7749 RVA: 0x0018B094 File Offset: 0x00189294
	public bool Boolean_2
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.MISS_ON_MOVE;
		}
	}

	// Token: 0x170004EB RID: 1259
	// (get) Token: 0x06001E46 RID: 7750 RVA: 0x0018B0B0 File Offset: 0x001892B0
	public bool Boolean_3
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.MISS_ON_TRANSITION;
		}
	}

	// Token: 0x170004EC RID: 1260
	// (get) Token: 0x06001E47 RID: 7751 RVA: 0x0018B0CC File Offset: 0x001892CC
	public float Single_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.MISS_ON_CRITICAL_DIST;
		}
	}

	// Token: 0x06001E48 RID: 7752 RVA: 0x0018B0E8 File Offset: 0x001892E8
	public GClass474(BotEnemiesController botEnemiesController, BotOwner owner) : base(owner)
	{
		this.BotEnemiesController_0 = botEnemiesController;
	}

	// Token: 0x06001E49 RID: 7753 RVA: 0x0018B10E File Offset: 0x0018930E
	public void Activate()
	{
		this.BotOwner_0.Mover.OnWayChanged += this.method_0;
	}

	// Token: 0x06001E4A RID: 7754 RVA: 0x002EE324 File Offset: 0x002EC524
	public void method_0(bool obj)
	{
		if (this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			return;
		}
		if (!this.BotOwner_0.Mover.Sprinting)
		{
			return;
		}
		if (Time.time - this.Float_0 < this.Float_1)
		{
			return;
		}
		if (!this.Boolean_0)
		{
			return;
		}
		this.Float_0 = Time.time;
		this.Int_0 = Mathf.Clamp(this.Int_0 + 2, 0, 2);
	}

	// Token: 0x06001E4B RID: 7755 RVA: 0x0018B12C File Offset: 0x0018932C
	public void Dispose()
	{
		if (this.BotOwner_0 == null)
		{
			return;
		}
		if (this.BotOwner_0.Mover == null)
		{
			return;
		}
		this.BotOwner_0.Mover.OnWayChanged += this.method_0;
	}

	// Token: 0x06001E4C RID: 7756 RVA: 0x002EE398 File Offset: 0x002EC598
	public bool ShouldApplyDamage(Player target, DamageInfoStruct damage, EBodyPart bodyPartType)
	{
		if (target == null || damage.Player == null)
		{
			return true;
		}
		if (target.IsAI)
		{
			return true;
		}
		if (damage.DamageType != EDamageType.Bullet)
		{
			return true;
		}
		if (!this.Bool_0 && this.Int_1 == damage.FireIndex)
		{
			return false;
		}
		this.Int_1 = damage.FireIndex;
		if (!this.BotOwner_0.IsDead)
		{
			if (this.BotOwner_0.BotState == EBotState.Active)
			{
				EnemyInfo enemyInfo;
				if (this.BotEnemiesController_0 == null || !this.BotEnemiesController_0.EnemyInfos.TryGetValue(target, out enemyInfo))
				{
					return true;
				}
				EPlayerState name = this.BotOwner_0.GetPlayer.MovementContext.CurrentState.Name;
				if (this.Boolean_3 && enemyInfo.Distance > this.Single_0)
				{
					if (name == EPlayerState.Transit2Prone || name == EPlayerState.Prone2Stand)
					{
						return false;
					}
					if (name == EPlayerState.Transition && this.BotOwner_0.GetPlayer.PoseLevel <= 1f)
					{
						return false;
					}
				}
				if (this.Int_0 > 0 && Time.time - this.Float_0 < this.Float_1 && enemyInfo.Distance > this.Single_0)
				{
					this.Int_0--;
					return false;
				}
				if (this.Boolean_1 && bodyPartType == EBodyPart.Head && enemyInfo.Distance > this.Single_0)
				{
					return false;
				}
				if (this.Boolean_2 && this.BotOwner_0.Mover.HasPathAndNoComplete && enemyInfo.Distance > this.Float_2)
				{
					return false;
				}
				if (this.method_1(enemyInfo, damage))
				{
					EnemyInfo enemyInfo2 = enemyInfo;
					int missRemain = enemyInfo2.MissRemain;
					enemyInfo2.MissRemain = missRemain - 1;
					if (enemyInfo.MissRemain < 0)
					{
						enemyInfo.MissRemain = 0;
					}
					this.Bool_0 = true;
					return false;
				}
				this.Bool_0 = false;
				return true;
			}
		}
		return true;
	}

	// Token: 0x06001E4D RID: 7757 RVA: 0x002EE564 File Offset: 0x002EC764
	public bool method_1(EnemyInfo info, DamageInfoStruct damage)
	{
		return info.MissRemain > 0 && damage.DamageType == EDamageType.Bullet && info.Distance > this.BotOwner_0.Settings.FileSettings.Aiming.MISS_DIST && info.PersonalShoot <= this.BotOwner_0.Settings.FileSettings.Aiming.MISS_FIRST_SOOTS;
	}

	// Token: 0x040015F0 RID: 5616
	[NonSerialized]
	public BotEnemiesController BotEnemiesController_0;

	// Token: 0x040015F1 RID: 5617
	[NonSerialized]
	public float Float_0;

	// Token: 0x040015F2 RID: 5618
	[NonSerialized]
	public float Float_1 = 2f;

	// Token: 0x040015F3 RID: 5619
	[NonSerialized]
	public int Int_0;

	// Token: 0x040015F4 RID: 5620
	[NonSerialized]
	public int Int_1;

	// Token: 0x040015F5 RID: 5621
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040015F6 RID: 5622
	[NonSerialized]
	public float Float_2 = 5f;
}
