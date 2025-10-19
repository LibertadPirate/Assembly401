using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;

// Token: 0x020003BF RID: 959
public class GClass481 : BotEnemyChooser
{
	// Token: 0x06001EF4 RID: 7924 RVA: 0x0018B823 File Offset: 0x00189A23
	public GClass481([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001EF5 RID: 7925 RVA: 0x002F1B8C File Offset: 0x002EFD8C
	public override EnemyInfo FindDangerEnemy()
	{
		if (!this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.BotFollower.HaveBoss)
		{
			EnemyInfo enemyInfo = this.method_0();
			if (enemyInfo != null)
			{
				return enemyInfo;
			}
		}
		if (!this.BotOwner_0.Memory.IsInCover || !(this.BotOwner_0.Brain.BaseBrain.CurLayerInfo is GClass160) || (this.BotOwner_0.Memory.HaveEnemy && !(this.BotOwner_0.Memory.GoalEnemy.Owner == null)))
		{
			return base.FindDangerEnemy();
		}
		BotEnemiesController enemiesController = this.BotOwner_0.EnemiesController;
		List<EnemyInfo> list = enemiesController.EnemyInfos.Values.Where(new Func<EnemyInfo, bool>(GClass481.Class241.class241_0.method_0)).ToList<EnemyInfo>();
		if (list.Count == 0)
		{
			return base.FindDangerEnemy();
		}
		float num = float.MaxValue;
		IPlayer player = null;
		foreach (EnemyInfo enemyInfo2 in list)
		{
			float num2 = 0f;
			float sqrMagnitude = (enemyInfo2.CurrPosition - this.BotOwner_0.Transform.position).sqrMagnitude;
			if ((sqrMagnitude <= this.BotOwner_0.Settings.FileSettings.Boss.TAGILLA_FEEL_ENEMY_DIST_SQR || enemyInfo2.IsVisible) && !enemyInfo2.Person.IsAI)
			{
				num2 += sqrMagnitude;
				if (num2 < num)
				{
					num = num2;
					player = enemyInfo2.Person;
				}
			}
		}
		if (player == null)
		{
			return base.FindDangerEnemy();
		}
		EnemyInfo enemyInfo3 = enemiesController.EnemyInfos[player];
		if (!this.BotOwner_0.BotsGroup.Enemies.ContainsKey(enemyInfo3.Person))
		{
			this.BotOwner_0.BotsGroup.AddEnemy(enemyInfo3.Person, EBotEnemyCause.tagillaFindENemy);
		}
		return enemyInfo3;
	}

	// Token: 0x06001EF6 RID: 7926 RVA: 0x002F1DA4 File Offset: 0x002EFFA4
	public EnemyInfo method_0()
	{
		if (this.BotOwner_0.IsFollower() && this.BotOwner_0.BotFollower.BossToFollow != null)
		{
			BotOwner botOwner = this.BotOwner_0.BotFollower.BossToFollow.Player().AIData.BotOwner;
			if (this.BotOwner_0.Memory.GoalEnemy == null && botOwner != null && botOwner.Memory.HaveEnemy)
			{
				this.BotOwner_0.BotsGroup.AddEnemy(botOwner.Memory.GoalEnemy.Person, EBotEnemyCause.synWithKilla);
				using (Dictionary<IPlayer, EnemyInfo>.Enumerator enumerator = this.BotOwner_0.EnemiesController.EnemyInfos.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<IPlayer, EnemyInfo> keyValuePair = enumerator.Current;
						if (Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(keyValuePair.Key.ProfileId) == Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(botOwner.Memory.GoalEnemy.Person.ProfileId))
						{
							this.BotOwner_0.BotsGroup.Enemies[keyValuePair.Key].Sync(botOwner.Memory.GoalEnemy);
							return keyValuePair.Value;
						}
					}
					goto IL_147;
				}
				EnemyInfo result;
				return result;
			}
			IL_147:
			return null;
		}
		return null;
	}

	// Token: 0x020022B1 RID: 8881
	[CompilerGenerated]
	[Serializable]
	public class Class241
	{
		// Token: 0x06010EDD RID: 69341 RVA: 0x002302D7 File Offset: 0x0022E4D7
		public bool method_0(EnemyInfo x)
		{
			return x.Person.HealthController.IsAlive && x.Person.Side != EPlayerSide.Savage;
		}

		// Token: 0x0400D160 RID: 53600
		public static readonly GClass481.Class241 class241_0 = new GClass481.Class241();

		// Token: 0x0400D161 RID: 53601
		public static Func<EnemyInfo, bool> func_0;
	}
}
