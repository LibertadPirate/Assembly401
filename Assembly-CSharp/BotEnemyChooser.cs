using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using JetBrains.Annotations;

// Token: 0x020003B2 RID: 946
public class BotEnemyChooser : GClass429
{
	// Token: 0x06001E4E RID: 7758 RVA: 0x002EE5D4 File Offset: 0x002EC7D4
	public static BotEnemyChooser Create(BotOwner owner)
	{
		WildSpawnType role = owner.Profile.Info.Settings.Role;
		if (role <= WildSpawnType.followerBigPipe)
		{
			if (role <= WildSpawnType.bossKilla)
			{
				if (role == WildSpawnType.bossTest)
				{
					return new GClass482(owner);
				}
				if (role == WildSpawnType.bossKilla)
				{
					goto IL_8A;
				}
			}
			else
			{
				if (role - WildSpawnType.bossGluhar <= 4)
				{
					return new GClass476(owner);
				}
				if (role - WildSpawnType.bossTagilla <= 1)
				{
					goto IL_91;
				}
				if (role == WildSpawnType.followerBigPipe)
				{
					return new GClass479(owner);
				}
			}
		}
		else if (role <= WildSpawnType.arenaFighterEvent)
		{
			if (role == WildSpawnType.followerZryachiy)
			{
				return new GClass475(owner);
			}
			if (role == WildSpawnType.arenaFighterEvent)
			{
				return new GClass478(owner);
			}
		}
		else
		{
			if (role == WildSpawnType.ravangeZryachiyEvent)
			{
				return new GClass477(owner);
			}
			if (role - WildSpawnType.infectedTagilla <= 1)
			{
				goto IL_91;
			}
			if (role == WildSpawnType.bossKillaAgro)
			{
				goto IL_8A;
			}
		}
		return new BotEnemyChooser(owner);
		IL_8A:
		return new GClass480(owner);
		IL_91:
		return new GClass481(owner);
	}

	// Token: 0x06001E4F RID: 7759 RVA: 0x0018B167 File Offset: 0x00189367
	public BotEnemyChooser([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001E50 RID: 7760 RVA: 0x002EE680 File Offset: 0x002EC880
	[CanBeNull]
	public virtual EnemyInfo FindDangerEnemy()
	{
		bool flag;
		if (flag = GClass398.Instance.IsTraceEnable())
		{
			this.LoggerBuilder = new StringBuilder();
			this.LoggerBuilder.Append(string.Format("prepare find enemy standart:{0} ", this.BotOwner_0.Id));
		}
		List<EnemyInfo> list = new List<EnemyInfo>();
		foreach (EnemyInfo enemyInfo in this.BotOwner_0.EnemiesController.EnemyInfos.Values)
		{
			if (flag)
			{
				this.LoggerBuilder.AppendLine();
				this.LoggerBuilder.Append(" Enemy " + enemyInfo.Person.Profile.Nickname + " ");
			}
			if (!enemyInfo.Person.HealthController.IsAlive)
			{
				if (flag)
				{
					this.LoggerBuilder.Append("isDead");
				}
			}
			else if (!enemyInfo.HaveSeen)
			{
				if (flag)
				{
					this.LoggerBuilder.Append("not HaveSeen");
				}
			}
			else if (!enemyInfo.ShallKnowEnemy())
			{
				if (flag)
				{
					this.LoggerBuilder.Append("not ShallKnowEnemy");
				}
			}
			else
			{
				list.Add(enemyInfo);
			}
		}
		if (flag)
		{
			int hashCode = this.LoggerBuilder.ToString().GetHashCode();
			this.OldHashPrepareLog = hashCode;
		}
		if (list.Count == 0)
		{
			return null;
		}
		return this.BetterEnemy(list, flag);
	}

	// Token: 0x06001E51 RID: 7761 RVA: 0x0018B170 File Offset: 0x00189370
	public virtual void Activate()
	{
	}

	// Token: 0x06001E52 RID: 7762 RVA: 0x002EE7FC File Offset: 0x002EC9FC
	public EnemyInfo BetterEnemy(List<EnemyInfo> enemiesInfos, bool isLogging)
	{
		if (enemiesInfos.Count == 0)
		{
			return null;
		}
		BotEnemiesController enemiesController = this.BotOwner_0.EnemiesController;
		float num = float.MaxValue;
		IPlayer player = null;
		if (isLogging)
		{
			this.LoggerBuilder = new StringBuilder();
			this.LoggerBuilder.Append(string.Format("find better enemy for bot:{0}", this.BotOwner_0.Id));
		}
		foreach (EnemyInfo enemyInfo in enemiesInfos)
		{
			if (isLogging)
			{
				this.LoggerBuilder.AppendLine();
				this.LoggerBuilder.Append("enemy " + enemyInfo.Person.Profile.Nickname + " == ");
			}
			if (enemyInfo.IgnoreUntilAggression)
			{
				if (isLogging)
				{
					this.LoggerBuilder.Append("IgnoreUntilAggression");
				}
			}
			else
			{
				float distance = enemyInfo.Distance;
				if (distance >= this.BotOwner_0.Settings.FileSettings.Mind.MAX_AGGRO_BOT_DIST && enemyInfo.IsVisible && distance > this.BotOwner_0.Settings.FileSettings.Mind.MAX_AGGRO_BOT_DIST_UPPER_LIMIT)
				{
					if (isLogging)
					{
						this.LoggerBuilder.Append(string.Format("too close distance:{0}", (int)distance));
					}
				}
				else
				{
					float num2 = this.CalcWeight(distance, enemyInfo);
					if (num2 < num)
					{
						num = num2;
						player = enemyInfo.Person;
					}
					if (isLogging)
					{
						this.LoggerBuilder.Append(string.Format(" weight:{0} {1}  addw:{2}", (int)num2, enemyInfo.GetDebugInfo(), enemyInfo.AdditionalWeightCauseHit()));
					}
				}
			}
		}
		if (player == null)
		{
			return null;
		}
		if (isLogging)
		{
			int hashCode = this.LoggerBuilder.ToString().GetHashCode();
			this.OldHashBetterLog = hashCode;
		}
		return enemiesController.EnemyInfos[player];
	}

	// Token: 0x06001E53 RID: 7763 RVA: 0x002EEA04 File Offset: 0x002ECC04
	public virtual float CalcWeight(float dist, EnemyInfo enemyInfo)
	{
		float num = dist;
		if (!enemyInfo.IsVisible)
		{
			switch (enemyInfo.VisibleType)
			{
			case EEnemyPartVisibleType.NotVisible:
				num += 100000f;
				break;
			case EEnemyPartVisibleType.GreenSence:
				num += 1000f;
				break;
			case EEnemyPartVisibleType.Sence:
				num += 1000f;
				break;
			}
		}
		if (!enemyInfo.CanShoot)
		{
			num += 20000f;
		}
		return num + enemyInfo.AdditionalWeightCauseHit();
	}

	// Token: 0x06001E54 RID: 7764 RVA: 0x0018B172 File Offset: 0x00189372
	public virtual void Dispose()
	{
	}

	// Token: 0x040015F7 RID: 5623
	[NonSerialized]
	public StringBuilder LoggerBuilder;

	// Token: 0x040015F8 RID: 5624
	[NonSerialized]
	public int OldHashBetterLog;

	// Token: 0x040015F9 RID: 5625
	[NonSerialized]
	public int OldHashPrepareLog;
}
