using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200045C RID: 1116
public class BotsGroupMarkOfUnknown
{
	// Token: 0x06002433 RID: 9267 RVA: 0x0030829C File Offset: 0x0030649C
	public BotsGroupMarkOfUnknown(BotsGroup groups)
	{
		this.Groups = groups;
		this.HaveSomeBodyWithMark = true;
		this.Groups.OnAddNeutral += this.method_0;
	}

	// Token: 0x06002434 RID: 9268 RVA: 0x0018F0C3 File Offset: 0x0018D2C3
	public void Dispose()
	{
		if (this.Groups != null)
		{
			this.Groups.OnAddNeutral -= this.method_0;
		}
		this.Groups = null;
	}

	// Token: 0x06002435 RID: 9269 RVA: 0x0018F0EB File Offset: 0x0018D2EB
	public void method_0(IPlayer player)
	{
		if (!player.IsAI && this.Groups.InitialBotMindSettings.CHECK_MARK_OF_UNKNOWS && this.HasMarkOfUnknown(player))
		{
			this.HaveSomeBodyWithMark = true;
		}
	}

	// Token: 0x06002436 RID: 9270 RVA: 0x0018F117 File Offset: 0x0018D317
	public void ManualUpdate()
	{
		if (!this.HaveSomeBodyWithMark)
		{
			return;
		}
		if (this.NextCheck < Time.time)
		{
			this.NextCheck = Time.time + 3f;
			this.method_1();
		}
	}

	// Token: 0x06002437 RID: 9271 RVA: 0x003082EC File Offset: 0x003064EC
	public void method_1()
	{
		this.ListToEnemies.Clear();
		bool haveSomeBodyWithMark = false;
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.Groups.Neutrals)
		{
			if (this.HasMarkOfUnknown(keyValuePair.Key))
			{
				haveSomeBodyWithMark = true;
				for (int i = 0; i < this.Groups.MembersCount; i++)
				{
					BotOwner botOwner = this.Groups.Member(i);
					if (botOwner.Settings.FileSettings.Mind.CHECK_MARK_OF_UNKNOWS && (botOwner.Position - keyValuePair.Key.Position).sqrMagnitude < this.SDIST_TO_ENEMY)
					{
						this.ListToEnemies.Add(keyValuePair.Key);
					}
				}
			}
		}
		this.HaveSomeBodyWithMark = haveSomeBodyWithMark;
		if (this.ListToEnemies.Count > 0)
		{
			foreach (IPlayer person in this.ListToEnemies)
			{
				this.Groups.AddEnemy(person, EBotEnemyCause.MarkOfUnknowsDist);
			}
		}
	}

	// Token: 0x06002438 RID: 9272 RVA: 0x0030843C File Offset: 0x0030663C
	public bool HasMarkOfUnknown(IPlayer player)
	{
		MarkOfUnknownItemClass markOfUnknownItemClass;
		return player.HasMarkOfUnknown(out markOfUnknownItemClass) && player.Loyalty.ReactOnMarkOnUnknowns;
	}

	// Token: 0x04001992 RID: 6546
	[NonSerialized]
	public BotsGroup Groups;

	// Token: 0x04001993 RID: 6547
	[NonSerialized]
	public float SDIST_TO_ENEMY = 3600f;

	// Token: 0x04001994 RID: 6548
	[NonSerialized]
	public List<IPlayer> ListToEnemies = new List<IPlayer>();

	// Token: 0x04001995 RID: 6549
	[NonSerialized]
	public bool HaveSomeBodyWithMark;

	// Token: 0x04001996 RID: 6550
	[NonSerialized]
	public float NextCheck;
}
