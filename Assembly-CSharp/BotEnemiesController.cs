using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003B0 RID: 944
public class BotEnemiesController : GClass429
{
	// Token: 0x06001E2F RID: 7727 RVA: 0x002EDF40 File Offset: 0x002EC140
	public static BotEnemiesController Create([NotNull] BotOwner owner)
	{
		WildSpawnType role = owner.Profile.Info.Settings.Role;
		if (role - WildSpawnType.bossZryachiy <= 1)
		{
			return new GClass473(owner);
		}
		if (role != WildSpawnType.bossBoar)
		{
			return new BotEnemiesController(owner);
		}
		return new GClass472(owner);
	}

	// Token: 0x170004E5 RID: 1253
	// (get) Token: 0x06001E30 RID: 7728 RVA: 0x0018AF7D File Offset: 0x0018917D
	public Dictionary<IPlayer, EnemyInfo> EnemyInfos { get; }

	// Token: 0x170004E6 RID: 1254
	// (get) Token: 0x06001E31 RID: 7729 RVA: 0x0018AF85 File Offset: 0x00189185
	public bool CanPursueAxeman
	{
		get
		{
			return this.CanPersueAxeman || this.BotOwner_0.PriorityAxeTarget.AllPursuit;
		}
	}

	// Token: 0x170004E7 RID: 1255
	// (get) Token: 0x06001E32 RID: 7730 RVA: 0x0018AFA1 File Offset: 0x001891A1
	// (set) Token: 0x06001E33 RID: 7731 RVA: 0x0018AFBD File Offset: 0x001891BD
	public bool HavePursuitableEnemy
	{
		get
		{
			return this.HavePersuitableEnemy || this.BotOwner_0.PriorityAxeTarget.AllPursuit;
		}
		set
		{
			if (this.CanPursueAxeman)
			{
				this.HavePersuitableEnemy = value;
			}
		}
	}

	// Token: 0x06001E34 RID: 7732 RVA: 0x0018AFCE File Offset: 0x001891CE
	public BotEnemiesController([NotNull] BotOwner owner) : base(owner)
	{
		this.EnemyInfos = new Dictionary<IPlayer, EnemyInfo>();
		this.MissController = new GClass474(this, owner);
	}

	// Token: 0x06001E35 RID: 7733 RVA: 0x002EDF84 File Offset: 0x002EC184
	public void Remove(IPlayer info)
	{
		EnemyInfo enemyInfo = this.EnemyInfos[info];
		enemyInfo.Dispose();
		this.EnemyInfos.Remove(info);
		this.CountEnemies--;
		bool flag = false;
		for (int i = 0; i < this.CountEnemies + 1; i++)
		{
			if (!flag && this.SortedInfos[i] == enemyInfo)
			{
				flag = true;
			}
			if (flag)
			{
				EnemyInfo enemyInfo2 = this.SortedInfos[i + 1];
				this.SortedInfos[i] = enemyInfo2;
				if (enemyInfo2 == null)
				{
					break;
				}
				enemyInfo2.PriorityIndex = i;
			}
		}
		bool havePursuitableEnemy = this.EnemyInfos.Keys.Any(new Func<IPlayer, bool>(BotEnemiesController.Class238.class238_0.method_0));
		this.HavePursuitableEnemy = havePursuitableEnemy;
	}

	// Token: 0x06001E36 RID: 7734 RVA: 0x0018AFFC File Offset: 0x001891FC
	public virtual EnemyInfo AddNew(BotsGroup botsGroup, IPlayer enemy, BotSettingsClass groupInfo)
	{
		return new EnemyInfo(botsGroup, enemy, this.BotOwner_0, groupInfo);
	}

	// Token: 0x06001E37 RID: 7735 RVA: 0x0018B00C File Offset: 0x0018920C
	public void Activate(bool globalPossibility)
	{
		this.CanPersueAxeman = (globalPossibility && this.BotOwner_0.Settings.FileSettings.Mind.WILL_PERSUE_AXEMAN);
		this.MissController.Activate();
	}

	// Token: 0x06001E38 RID: 7736 RVA: 0x002EE040 File Offset: 0x002EC240
	public void SetInfo(IPlayer enemy, EnemyInfo info)
	{
		this.EnemyInfos[enemy] = info;
		if (info.Person.AIData.ShallPursuit || this.BotOwner_0.PriorityAxeTarget.AllPursuit)
		{
			this.HavePursuitableEnemy = true;
		}
		this.SortedInfos[this.CountEnemies] = info;
		info.PriorityIndex = this.CountEnemies;
		this.CountEnemies++;
	}

	// Token: 0x06001E39 RID: 7737 RVA: 0x002EE0B0 File Offset: 0x002EC2B0
	public void UpdateFor(EnemyInfo info)
	{
		int priorityIndex = info.PriorityIndex;
		if (priorityIndex > 0)
		{
			EnemyInfo enemyInfo = this.SortedInfos[priorityIndex - 1];
			if (enemyInfo != null && enemyInfo.Distance > info.Distance)
			{
				this.method_0(priorityIndex, priorityIndex - 1);
			}
		}
	}

	// Token: 0x06001E3A RID: 7738 RVA: 0x0018B03F File Offset: 0x0018923F
	public void UpdateFor(EnemyInfo info, bool mainEnemy)
	{
	}

	// Token: 0x06001E3B RID: 7739 RVA: 0x002EE0F0 File Offset: 0x002EC2F0
	public void DrawGizmos()
	{
		Vector3 up = Vector3.up;
		for (int i = 0; i < this.CountEnemies; i++)
		{
			EnemyInfo enemyInfo = this.SortedInfos[i];
			int priorityIndex = enemyInfo.PriorityIndex;
			Color color = Color.red;
			if (priorityIndex > 6)
			{
				color = Color.yellow;
				if (priorityIndex > 8)
				{
					color = Color.green;
				}
			}
			Gizmos.color = color;
			Gizmos.DrawLine(up + this.BotOwner_0.Position, up + enemyInfo.CurrPosition);
		}
	}

	// Token: 0x06001E3C RID: 7740 RVA: 0x002EE16C File Offset: 0x002EC36C
	public void CheckEnemyPursuit(PlayerAIDataClass aiData)
	{
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.EnemyInfos)
		{
			if (keyValuePair.Key.AIData == aiData)
			{
				this.HavePursuitableEnemy = true;
				break;
			}
		}
	}

	// Token: 0x06001E3D RID: 7741 RVA: 0x0018B041 File Offset: 0x00189241
	public bool IsEnemy(IPlayer player)
	{
		return this.EnemyInfos.ContainsKey(player);
	}

	// Token: 0x06001E3E RID: 7742 RVA: 0x002EE1D4 File Offset: 0x002EC3D4
	public void SetSameEnemy(EnemyInfo enemyInfo)
	{
		if (enemyInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.EnemyInfos)
		{
			if (keyValuePair.Value.Person.Id == enemyInfo.Person.Id)
			{
				this.BotOwner_0.Memory.GoalEnemy = keyValuePair.Value;
				break;
			}
		}
	}

	// Token: 0x06001E3F RID: 7743 RVA: 0x002EE260 File Offset: 0x002EC460
	public void HitTarget(Player target, DamageInfoStruct damageInfo, EBodyPart bodyPart)
	{
		EnemyInfo enemyInfo;
		if (this.EnemyInfos.TryGetValue(target, out enemyInfo))
		{
			enemyInfo.LastDoHitTime = Time.time;
		}
	}

	// Token: 0x06001E40 RID: 7744 RVA: 0x002EE288 File Offset: 0x002EC488
	public void method_0(int a, int b)
	{
		EnemyInfo enemyInfo = this.SortedInfos[a];
		this.SortedInfos[a] = this.SortedInfos[b];
		this.SortedInfos[a].PriorityIndex = a;
		this.SortedInfos[b] = enemyInfo;
		enemyInfo.PriorityIndex = b;
	}

	// Token: 0x06001E41 RID: 7745 RVA: 0x002EE2CC File Offset: 0x002EC4CC
	public void ShootDone()
	{
		if (this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.GoalEnemy.FirstTimeShoot < 0f)
		{
			this.BotOwner_0.Memory.GoalEnemy.FirstTimeShoot = Time.time;
		}
	}

	// Token: 0x06001E42 RID: 7746 RVA: 0x0018B04F File Offset: 0x0018924F
	public void Dispose()
	{
		this.MissController.Dispose();
	}

	// Token: 0x040015E7 RID: 5607
	public const int CLOSE = 6;

	// Token: 0x040015E8 RID: 5608
	public const int MID = 8;

	// Token: 0x040015E9 RID: 5609
	[NonSerialized]
	public EnemyInfo[] SortedInfos = new EnemyInfo[100];

	// Token: 0x040015EA RID: 5610
	[NonSerialized]
	public int CountEnemies;

	// Token: 0x040015EB RID: 5611
	[NonSerialized]
	public bool HavePersuitableEnemy;

	// Token: 0x040015EC RID: 5612
	[NonSerialized]
	public bool CanPersueAxeman;

	// Token: 0x040015EE RID: 5614
	public EnemyInfo BestObservedEnemy;

	// Token: 0x040015EF RID: 5615
	public GClass474 MissController;

	// Token: 0x020022AE RID: 8878
	[CompilerGenerated]
	[Serializable]
	public class Class238
	{
		// Token: 0x06010ED4 RID: 69332 RVA: 0x00230222 File Offset: 0x0022E422
		public bool method_0(IPlayer x)
		{
			return x.AIData.ShallPursuit;
		}

		// Token: 0x0400D15A RID: 53594
		public static readonly BotEnemiesController.Class238 class238_0 = new BotEnemiesController.Class238();

		// Token: 0x0400D15B RID: 53595
		public static Func<IPlayer, bool> func_0;
	}
}
