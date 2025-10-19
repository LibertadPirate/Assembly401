using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003B6 RID: 950
public class GClass475 : BotEnemyChooser
{
	// Token: 0x06001EBB RID: 7867 RVA: 0x0018B60F File Offset: 0x0018980F
	public GClass475([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001EBC RID: 7868 RVA: 0x002F0500 File Offset: 0x002EE700
	public override EnemyInfo FindDangerEnemy()
	{
		if (!this.BotOwner_0.BotFollower.HaveBoss)
		{
			return base.FindDangerEnemy();
		}
		if (!this.BotOwner_0.BotFollower.BossToFollow.Player().HealthController.IsAlive)
		{
			return base.FindDangerEnemy();
		}
		if (this.HashSet_0.Count > 0)
		{
			this.HashSet_0.Clear();
		}
		if (this.BotOwner_0.BotFollower.BossToFollow.IsAI)
		{
			BotOwner botOwner = this.BotOwner_0.BotFollower.BossToFollow.Player().AIData.BotOwner;
			ZyriachyBossLogicClass zyriachyBossLogicClass = botOwner.Boss.BossLogic as ZyriachyBossLogicClass;
			if (zyriachyBossLogicClass != null)
			{
				if (botOwner.Memory.HaveEnemy && !zyriachyBossLogicClass.HaveHitFrom(botOwner.Memory.GoalEnemy.Person.Id))
				{
					this.method_2(botOwner.Memory.GoalEnemy);
				}
				if (this.method_1())
				{
					foreach (BotOwner botOwner2 in botOwner.Boss.Followers)
					{
						if (botOwner2.Id != this.BotOwner_0.Id && botOwner2.Memory.HaveEnemy)
						{
							IPlayer person = botOwner2.Memory.GoalEnemy.Person;
							if (!zyriachyBossLogicClass.HaveHitFrom(botOwner.Memory.GoalEnemy.Person.Id))
							{
								this.HashSet_0.Add(person.Id);
							}
						}
					}
				}
			}
		}
		bool flag = GClass398.Instance.IsTraceEnable();
		this.StringBuilder_0 = new StringBuilder();
		if (flag)
		{
			this.StringBuilder_0.Append(string.Format("prepare find enemy for zryachiy:{0} ", this.BotOwner_0.Id));
		}
		List<EnemyInfo> list = new List<EnemyInfo>();
		foreach (EnemyInfo enemyInfo in this.BotOwner_0.EnemiesController.EnemyInfos.Values)
		{
			if (flag)
			{
				this.StringBuilder_0.AppendLine();
				this.StringBuilder_0.Append(" Enemy " + enemyInfo.Person.Profile.Nickname + " ");
			}
			if (!enemyInfo.Person.HealthController.IsAlive)
			{
				if (flag)
				{
					this.StringBuilder_0.Append("isDead");
				}
			}
			else if (!enemyInfo.HaveSeen)
			{
				if (flag)
				{
					this.StringBuilder_0.Append("not HaveSeen");
				}
			}
			else if (!enemyInfo.ShallKnowEnemy())
			{
				if (flag)
				{
					this.StringBuilder_0.Append("not ShallKnowEnemy");
				}
			}
			else if (this.HashSet_0.Contains(enemyInfo.Person.Id))
			{
				if (flag)
				{
					this.StringBuilder_0.Append(" _ignoreId");
				}
			}
			else if (!this.method_0(enemyInfo))
			{
				if (flag)
				{
					this.StringBuilder_0.Append(" not SpendEnought");
				}
			}
			else
			{
				list.Add(enemyInfo);
			}
		}
		if (flag)
		{
			int hashCode = this.StringBuilder_0.ToString().GetHashCode();
			this.Int_0 = hashCode;
		}
		return base.BetterEnemy(list, flag);
	}

	// Token: 0x06001EBD RID: 7869 RVA: 0x002F0884 File Offset: 0x002EEA84
	public override float CalcWeight(float dist, EnemyInfo enemyInfo)
	{
		float num = dist;
		if (!enemyInfo.IsVisible)
		{
			num += 1000000f;
		}
		if (!enemyInfo.CanShoot)
		{
			num += 1000000f;
		}
		return num;
	}

	// Token: 0x06001EBE RID: 7870 RVA: 0x002F08B4 File Offset: 0x002EEAB4
	public bool method_0(EnemyInfo info)
	{
		GClass541 gclass = info as GClass541;
		if (gclass != null)
		{
			ZyriachyBossLogicClass zyriachyBossLogicClass = this.BotOwner_0.BotFollower.BossToFollow.Player().AIData.BotOwner.Boss.BossLogic as ZyriachyBossLogicClass;
			return (zyriachyBossLogicClass != null && zyriachyBossLogicClass.HaveHitFrom(info.Person.Id)) || gclass.SpendedAtAttackZone(3f);
		}
		return true;
	}

	// Token: 0x06001EBF RID: 7871 RVA: 0x0018B623 File Offset: 0x00189823
	public bool method_1()
	{
		return false;
	}

	// Token: 0x06001EC0 RID: 7872 RVA: 0x002F0920 File Offset: 0x002EEB20
	public void method_2(EnemyInfo bossEnemyInfo)
	{
		GClass541 gclass = bossEnemyInfo as GClass541;
		if (gclass != null)
		{
			if (gclass.CloseZone)
			{
				return;
			}
			if (gclass.CanShootCauseTime())
			{
				return;
			}
		}
		IPlayer person = bossEnemyInfo.Person;
		EnemyInfo enemyInfo;
		if (!this.BotOwner_0.EnemiesController.EnemyInfos.TryGetValue(person, out enemyInfo))
		{
			return;
		}
		if (enemyInfo.Distance > 15f && bossEnemyInfo.CanShoot && bossEnemyInfo.IsVisible)
		{
			if (bossEnemyInfo.PersonalLastShootTime >= 0f)
			{
				this.method_3(bossEnemyInfo, person);
				return;
			}
			if (Time.time - bossEnemyInfo.LastChangeVisionTime < 15f)
			{
				this.HashSet_0.Add(person.Id);
				return;
			}
		}
		else
		{
			if (bossEnemyInfo.PersonalLastShootTime < 0f)
			{
				this.HashSet_0.Add(person.Id);
				return;
			}
			this.method_3(bossEnemyInfo, person);
		}
	}

	// Token: 0x06001EC1 RID: 7873 RVA: 0x002F09EC File Offset: 0x002EEBEC
	public void method_3(EnemyInfo bossEnemyInfo, IPlayer person)
	{
		if (bossEnemyInfo.FirstTimeShoot > 0f)
		{
			if (Time.time - bossEnemyInfo.FirstTimeShoot < 15f)
			{
				this.HashSet_0.Add(person.Id);
				return;
			}
		}
		else
		{
			GClass541 gclass = bossEnemyInfo as GClass541;
			if (gclass != null && gclass.SpendedAtAttackZone(3f))
			{
				this.HashSet_0.Add(person.Id);
			}
		}
	}

	// Token: 0x04001633 RID: 5683
	public const float PERIOD_OF_BOSS_ATTACK_TO_START_FIGHT = 15f;

	// Token: 0x04001634 RID: 5684
	[NonSerialized]
	public HashSet<int> HashSet_0 = new HashSet<int>();

	// Token: 0x04001635 RID: 5685
	[NonSerialized]
	public StringBuilder StringBuilder_0;

	// Token: 0x04001636 RID: 5686
	[NonSerialized]
	public int Int_0;
}
