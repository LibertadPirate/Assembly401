using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Comfort.Common;
using EFT;
using EFT.Game.Spawning;
using EFT.Quests;

// Token: 0x0200057B RID: 1403
public class GClass675
{
	// Token: 0x170007C4 RID: 1988
	// (get) Token: 0x06002D79 RID: 11641 RVA: 0x0019511F File Offset: 0x0019331F
	public float Single_0
	{
		get
		{
			return 360f;
		}
	}

	// Token: 0x06002D7A RID: 11642 RVA: 0x00195126 File Offset: 0x00193326
	public GClass675(Action<BossLocationSpawn> activateWave)
	{
		this.Action_0 = activateWave;
	}

	// Token: 0x06002D7B RID: 11643 RVA: 0x00195140 File Offset: 0x00193340
	public void Run()
	{
		this.IplayersCollection_0 = Singleton<GameWorld>.Instance;
		this.IplayersCollection_0.OnPersonAdd += this.method_0;
		this.method_2();
	}

	// Token: 0x06002D7C RID: 11644 RVA: 0x0032A8DC File Offset: 0x00328ADC
	public void AddWave(BossLocationSpawn wave)
	{
		if (this.IBotTimer == null)
		{
			this.IBotTimer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)this.Single_0), true);
			this.IBotTimer.OnTimer += this.method_2;
		}
		this.List_0.Add(wave);
		this.method_2();
	}

	// Token: 0x06002D7D RID: 11645 RVA: 0x0032A93C File Offset: 0x00328B3C
	public void method_0(IPlayer playerToTest)
	{
		try
		{
			this.method_3(playerToTest);
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06002D7E RID: 11646 RVA: 0x0019516A File Offset: 0x0019336A
	public bool method_1(BossLocationSpawn wave, string playerQuestId)
	{
		if ((string.IsNullOrEmpty(wave.TriggerId) || wave.TriggerId == playerQuestId) && !wave.Activated)
		{
			this.Action_0(wave);
			return true;
		}
		return false;
	}

	// Token: 0x06002D7F RID: 11647 RVA: 0x0032A968 File Offset: 0x00328B68
	public void method_2()
	{
		foreach (IPlayer playerToTest in this.IplayersCollection_0.ToList<IPlayer>())
		{
			this.method_3(playerToTest);
		}
	}

	// Token: 0x06002D80 RID: 11648 RVA: 0x0032A9C4 File Offset: 0x00328BC4
	public void method_3(IPlayer playerToTest)
	{
		bool flag = GClass398.Instance.IsTraceEnable();
		if (playerToTest.IsAI)
		{
			return;
		}
		Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(playerToTest.ProfileId);
		if (!(alivePlayerByProfileID == null) && alivePlayerByProfileID.AbstractQuestControllerClass != null)
		{
			List<QuestClass> list = alivePlayerByProfileID.AbstractQuestControllerClass.Quests.Where(new Func<QuestClass, bool>(alivePlayerByProfileID.AbstractQuestControllerClass.IsQuestForCurrentProfile)).ToList<QuestClass>();
			StringBuilder stringBuilder = new StringBuilder();
			if (flag)
			{
				List<QuestClass> list2 = alivePlayerByProfileID.AbstractQuestControllerClass.Quests.ToList<QuestClass>();
				stringBuilder.Append(string.Format("AI checking quests for {0}  quests:{1} [ALL QUESTS:{2}", playerToTest.Profile.Nickname, list.Count, list2.Count));
				foreach (QuestClass questClass in list2)
				{
					stringBuilder.Append(" " + questClass.Id + " ");
				}
				stringBuilder.Append("]");
			}
			foreach (QuestClass questClass2 in list)
			{
				if (questClass2.QuestStatus == EQuestStatus.Started)
				{
					if (flag)
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							" ",
							questClass2.Id,
							" name:",
							questClass2.QuestTypeName,
							" waveQuest:"
						}));
					}
					for (int i = 0; i < this.List_0.Count; i++)
					{
						BossLocationSpawn bossLocationSpawn = this.List_0[i];
						if (flag)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								" (",
								bossLocationSpawn.BossZone,
								"  ",
								bossLocationSpawn.BossEscortType,
								") "
							}));
						}
						if (this.method_1(bossLocationSpawn, questClass2.Id))
						{
							this.List_0.Remove(bossLocationSpawn);
							i--;
						}
					}
				}
			}
			return;
		}
	}

	// Token: 0x06002D81 RID: 11649 RVA: 0x0019519E File Offset: 0x0019339E
	public void Dispose()
	{
		if (this.IplayersCollection_0 != null)
		{
			this.IplayersCollection_0.OnPersonAdd -= this.method_0;
		}
	}

	// Token: 0x0400245B RID: 9307
	[NonSerialized]
	public List<BossLocationSpawn> List_0 = new List<BossLocationSpawn>();

	// Token: 0x0400245C RID: 9308
	[NonSerialized]
	public GClass641.IBotTimer IBotTimer;

	// Token: 0x0400245D RID: 9309
	[NonSerialized]
	public IPlayersCollection IplayersCollection_0;

	// Token: 0x0400245E RID: 9310
	[NonSerialized]
	public Action<BossLocationSpawn> Action_0;
}
