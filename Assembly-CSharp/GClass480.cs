using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;

// Token: 0x020003BE RID: 958
public class GClass480 : BotEnemyChooser
{
	// Token: 0x06001EF1 RID: 7921 RVA: 0x0018B81A File Offset: 0x00189A1A
	public GClass480([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001EF2 RID: 7922 RVA: 0x002F19FC File Offset: 0x002EFBFC
	public override EnemyInfo FindDangerEnemy()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			EnemyInfo enemyInfo = this.method_0();
			if (enemyInfo != null)
			{
				return enemyInfo;
			}
		}
		return base.FindDangerEnemy();
	}

	// Token: 0x06001EF3 RID: 7923 RVA: 0x002F1A30 File Offset: 0x002EFC30
	public EnemyInfo method_0()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null && this.BotOwner_0.Boss.Followers.Count > 0)
		{
			BotOwner botOwner = this.BotOwner_0.Boss.Followers[0];
			if (botOwner.Memory.HaveEnemy && !this.BotOwner_0.Memory.HaveEnemy)
			{
				this.BotOwner_0.BotsGroup.AddEnemy(botOwner.Memory.GoalEnemy.Person, EBotEnemyCause.KillaSyncTagilla);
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
					goto IL_13D;
				}
				EnemyInfo result;
				return result;
			}
		}
		IL_13D:
		return null;
	}
}
