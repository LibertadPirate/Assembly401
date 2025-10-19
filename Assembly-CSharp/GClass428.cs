using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000275 RID: 629
public class GClass428
{
	// Token: 0x170003E8 RID: 1000
	// (get) Token: 0x060010B2 RID: 4274 RVA: 0x00180C0E File Offset: 0x0017EE0E
	// (set) Token: 0x060010B3 RID: 4275 RVA: 0x00180C16 File Offset: 0x0017EE16
	public float StartWarnedTime { get; set; }

	// Token: 0x060010B4 RID: 4276 RVA: 0x00180C1F File Offset: 0x0017EE1F
	public GClass428()
	{
		this.ComeInsideTime = Time.time;
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x002AA938 File Offset: 0x002A8B38
	public bool ShallAttack(BotOwner boss, IPlayer targetPlayer)
	{
		return this.method_2(boss, targetPlayer) || (!this.Bool_0 && (this.Int_0 > boss.Settings.FileSettings.Boss.COME_INSIDE_TIMES || Time.time - this.ComeInsideTime > boss.Settings.FileSettings.Boss.TOTAL_TIME_KILL || (this.StartWarnedTime > 0f && (Time.time - this.StartWarnedTime > boss.Settings.FileSettings.Boss.TOTAL_TIME_KILL_AFTER_START_WARN || (this.WarnedTime > 0f && Time.time - this.WarnedTime > boss.Settings.FileSettings.Boss.TOTAL_TIME_KILL_AFTER_WARN)))));
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x00180C48 File Offset: 0x0017EE48
	public void ComeAway()
	{
		this.Bool_0 = true;
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x00180C51 File Offset: 0x0017EE51
	public void SetStartWarnTime()
	{
		if (this.Bool_1)
		{
			return;
		}
		this.Bool_1 = true;
		this.StartWarnedTime = Time.time;
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x00180C6E File Offset: 0x0017EE6E
	public void Return()
	{
		this.Bool_1 = false;
		this.StartWarnedTime = -1f;
		this.Int_0++;
		this.Bool_0 = false;
		this.ComeInsideTime = Time.time;
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x002AAA0C File Offset: 0x002A8C0C
	public int method_0(int playerId)
	{
		if (this.Dictionary_0.ContainsKey(playerId))
		{
			Dictionary<int, int> dictionary_ = this.Dictionary_0;
			int num = dictionary_[playerId];
			dictionary_[playerId] = num + 1;
			return this.Dictionary_0[playerId];
		}
		this.Dictionary_0.Add(playerId, 1);
		return 1;
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x00180CA2 File Offset: 0x0017EEA2
	public void method_1(int playerId)
	{
		if (this.Dictionary_0.ContainsKey(playerId))
		{
			this.Dictionary_0[playerId] = 0;
			return;
		}
		this.Dictionary_0.Add(playerId, 0);
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x002AAA5C File Offset: 0x002A8C5C
	public bool method_2(BotOwner boss, IPlayer targetPlayer)
	{
		if (this.method_3(boss, targetPlayer))
		{
			return true;
		}
		for (int i = 0; i < boss.Boss.Followers.Count; i++)
		{
			BotOwner bot = boss.Boss.Followers[i];
			if (this.method_3(bot, targetPlayer))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x002AAAB0 File Offset: 0x002A8CB0
	public bool method_3(BotOwner bot, IPlayer targetPlayer)
	{
		if (this.method_4(bot, targetPlayer))
		{
			int num = this.method_0(bot.Id);
			if (!targetPlayer.IsAI && num > LocalBotSettingsProviderClass.Core.LOOK_TIMES_TO_KILL_PLAYER)
			{
				return true;
			}
			if (targetPlayer.IsAI && num > LocalBotSettingsProviderClass.Core.LOOK_TIMES_TO_KILL_BOT)
			{
				return true;
			}
		}
		else
		{
			this.method_1(bot.Id);
		}
		return false;
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x002AAB10 File Offset: 0x002A8D10
	public bool method_4(BotOwner bot, IPlayer player)
	{
		return !(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId).HandsController == null) && Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId).HandsController.IsAiming && bot.IsEnemyLookingAtMe(player);
	}

	// Token: 0x04000D56 RID: 3414
	public float ComeInsideTime;

	// Token: 0x04000D57 RID: 3415
	public float WarnedTime = -1f;

	// Token: 0x04000D58 RID: 3416
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000D59 RID: 3417
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000D5A RID: 3418
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04000D5B RID: 3419
	[NonSerialized]
	public int Int_0;

	// Token: 0x04000D5C RID: 3420
	[NonSerialized]
	public Dictionary<int, int> Dictionary_0 = new Dictionary<int, int>();
}
