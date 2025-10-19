using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000262 RID: 610
public class GClass438 : GClass437
{
	// Token: 0x06000FE0 RID: 4064 RVA: 0x002A7F80 File Offset: 0x002A6180
	public GClass438(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
		this.Gclass25_0 = new GClass25(5f, new Action(this.method_6), false);
		this.Gclass25_1 = new GClass25(4f, new Action(this.method_4), false);
		this.method_5();
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x002A7FEC File Offset: 0x002A61EC
	public void method_4()
	{
		if (this.Bool_4)
		{
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		if ((goalEnemy.IsVisible || Time.time - goalEnemy.TimeLastSeenReal < 1f) && this.BotOwner_0.BotsGroup.Enemies.Count >= 3)
		{
			this.Bool_4 = true;
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.LocateHostiles, true, null);
			Singleton<BotEventHandler>.Instance.AnyEvent("MASS_HELPERS_EVENT");
		}
	}

	// Token: 0x06000FE2 RID: 4066 RVA: 0x002A807C File Offset: 0x002A627C
	public override void BossLogicUpdate()
	{
		this.Gclass25_1.Update();
		this.Gclass25_0.Update();
		if (this.List_0.Count > 0)
		{
			AIMinePoint aiminePoint = this.List_0[0];
			this.List_0.Remove(aiminePoint);
			if (!this.BotOwner_0.MinesData.PlantHereNow(aiminePoint))
			{
				return;
			}
		}
		base.BossLogicUpdate();
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x002A80E4 File Offset: 0x002A62E4
	public void method_5()
	{
		if (this.Bool_3)
		{
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		this.Bool_3 = true;
		List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
		List<AIMinePoint> mines = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIMinesPositions.Mines;
		if (mines == null)
		{
			return;
		}
		int num = 0;
		foreach (AIMinePoint aiminePoint in mines)
		{
			if (num > 10)
			{
				break;
			}
			if (goalEnemy == null || (aiminePoint.Position - goalEnemy.CurrPosition).sqrMagnitude <= 225f)
			{
				bool flag = true;
				using (List<Player>.Enumerator enumerator2 = allAlivePlayersList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Player player = enumerator2.Current;
						if (!player.IsAI && (aiminePoint.Position - player.Position).sqrMagnitude < 16f)
						{
							flag = false;
							break;
						}
					}
					goto IL_119;
				}
				IL_103:
				this.List_0.Add(aiminePoint);
				num++;
				continue;
				IL_119:
				if (flag)
				{
					goto IL_103;
				}
			}
		}
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x002A8244 File Offset: 0x002A6444
	public void method_6()
	{
		if (this.Int_1 > 0)
		{
			return;
		}
		EnemyInfo enemyInfo = this.BotOwner_0.Memory.GoalEnemy;
		if (enemyInfo == null)
		{
			enemyInfo = this.BotOwner_0.Memory.LastEnemy;
		}
		if (enemyInfo == null)
		{
			return;
		}
		if (Time.time - enemyInfo.PersonalLastSeenTime > this.Float_0)
		{
			this.Int_1++;
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.LocateHostiles, true, null);
			Singleton<BotEventHandler>.Instance.AnyEvent("AGRO_HELPERS_EVENT");
		}
	}

	// Token: 0x04000D19 RID: 3353
	[NonSerialized]
	public const string String_2 = "AGRO_HELPERS_EVENT";

	// Token: 0x04000D1A RID: 3354
	[NonSerialized]
	public const string String_3 = "MASS_HELPERS_EVENT";

	// Token: 0x04000D1B RID: 3355
	[NonSerialized]
	public float Float_0 = 10f;

	// Token: 0x04000D1C RID: 3356
	[NonSerialized]
	public int Int_1;

	// Token: 0x04000D1D RID: 3357
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x04000D1E RID: 3358
	[NonSerialized]
	public GClass25 Gclass25_1;

	// Token: 0x04000D1F RID: 3359
	[NonSerialized]
	public List<AIMinePoint> List_0 = new List<AIMinePoint>();

	// Token: 0x04000D20 RID: 3360
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04000D21 RID: 3361
	[NonSerialized]
	public const int Int_3 = 10;

	// Token: 0x04000D22 RID: 3362
	[NonSerialized]
	public const float Float_1 = 225f;

	// Token: 0x04000D23 RID: 3363
	public const float SDIST_SAFE_PREWARM = 16f;

	// Token: 0x04000D24 RID: 3364
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04000D25 RID: 3365
	[NonSerialized]
	public bool Bool_4;
}
