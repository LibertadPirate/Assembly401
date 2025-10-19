using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003B8 RID: 952
public class GClass477 : BotEnemyChooser
{
	// Token: 0x06001EC4 RID: 7876 RVA: 0x0018B651 File Offset: 0x00189851
	public GClass477([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001EC5 RID: 7877 RVA: 0x002F0A58 File Offset: 0x002EEC58
	public override void Activate()
	{
		base.Activate();
		this.HashSet_0 = this.BotOwner_0.BotsGroup.BotGame.BotsController.EventsController.BotHalloweenEvent.PlayersIdsToKill;
		if (GClass398.Instance.IsTraceEnable())
		{
			StringBuilder stringBuilder = new StringBuilder("RavangeZryachiyEnemiesChooser playersIdsToKill:");
			foreach (int num in this.HashSet_0)
			{
				stringBuilder.Append(string.Format(" {0}", num));
			}
		}
		this.Float_0 = Time.time + 2f;
		HashSet<string> playersProfilesIdsToKill = this.BotOwner_0.BotsGroup.BotGame.BotsController.EventsController.BotHalloweenEvent.PlayersProfilesIdsToKill;
		foreach (string profileID in playersProfilesIdsToKill)
		{
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(profileID);
			if (alivePlayerByProfileID != null)
			{
				this.BotOwner_0.BotsGroup.AddEnemy(alivePlayerByProfileID, EBotEnemyCause.ravangeZryachiy);
			}
		}
		if (playersProfilesIdsToKill.Count > 0)
		{
			string profileID2 = playersProfilesIdsToKill.RandomElement<string>();
			Player alivePlayerByProfileID2 = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(profileID2);
			if (alivePlayerByProfileID2 != null)
			{
				CustomNavigationPoint freeClosePoint = this.BotOwner_0.Covers.GetFreeClosePoint(alivePlayerByProfileID2.Position, 15f, false);
				if (freeClosePoint != null)
				{
					this.BotOwner_0.Mover.Teleport(freeClosePoint.Position);
				}
			}
		}
	}

	// Token: 0x06001EC6 RID: 7878 RVA: 0x002F0C04 File Offset: 0x002EEE04
	public override EnemyInfo FindDangerEnemy()
	{
		bool isLogging = GClass398.Instance.IsTraceEnable();
		List<EnemyInfo> list = this.BotOwner_0.EnemiesController.EnemyInfos.Values.ToList<EnemyInfo>();
		EnemyInfo enemyInfo;
		if (this.Float_0 > Time.time && this.HashSet_0.Count > 0)
		{
			List<EnemyInfo> list2 = list.Where(new Func<EnemyInfo, bool>(this.method_0)).ToList<EnemyInfo>();
			if (list2.Count > 0)
			{
				enemyInfo = base.BetterEnemy(list2, isLogging);
				if (enemyInfo != null && this.Int_0 != enemyInfo.Person.Id)
				{
					this.Int_0 = enemyInfo.Person.Id;
				}
				return enemyInfo;
			}
		}
		enemyInfo = base.BetterEnemy(list, isLogging);
		if (enemyInfo != null && this.Int_0 != enemyInfo.Person.Id)
		{
			this.Int_0 = enemyInfo.Person.Id;
		}
		return enemyInfo;
	}

	// Token: 0x06001EC7 RID: 7879 RVA: 0x0018B66C File Offset: 0x0018986C
	[CompilerGenerated]
	public bool method_0(EnemyInfo x)
	{
		return this.HashSet_0.Contains(x.Person.Id);
	}

	// Token: 0x04001638 RID: 5688
	[NonSerialized]
	public HashSet<int> HashSet_0 = new HashSet<int>();

	// Token: 0x04001639 RID: 5689
	[NonSerialized]
	public int Int_0 = -1;

	// Token: 0x0400163A RID: 5690
	[NonSerialized]
	public float Float_0;
}
