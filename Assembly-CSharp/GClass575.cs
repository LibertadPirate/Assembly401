using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using JetBrains.Annotations;

// Token: 0x0200045D RID: 1117
public class GClass575
{
	// Token: 0x06002439 RID: 9273 RVA: 0x00308460 File Offset: 0x00306660
	public GClass575()
	{
		this.Data = new Dictionary<WildSpawnType, BotsGroup>();
		foreach (WildSpawnType key in GClass575.WildSpawnType_0)
		{
			this.Data.Add(key, null);
		}
	}

	// Token: 0x0600243A RID: 9274 RVA: 0x003084BC File Offset: 0x003066BC
	[CanBeNull]
	public BotsGroup Group(bool isBossOrFollower, WildSpawnType spawnType)
	{
		if (isBossOrFollower)
		{
			foreach (BotsGroup botsGroup in this.HashSet_0)
			{
				if (this.method_0(botsGroup, spawnType))
				{
					return botsGroup;
				}
			}
			return null;
		}
		foreach (KeyValuePair<WildSpawnType, BotsGroup> keyValuePair in this.Data)
		{
			BotsGroup value = keyValuePair.Value;
			if (value != null && this.method_0(value, spawnType))
			{
				return value;
			}
		}
		foreach (BotsGroup botsGroup2 in this.List_0)
		{
			if (this.method_0(botsGroup2, spawnType))
			{
				return botsGroup2;
			}
		}
		return null;
	}

	// Token: 0x0600243B RID: 9275 RVA: 0x003085CC File Offset: 0x003067CC
	[CanBeNull]
	public List<BotsGroup> GetAllGroupsDebug()
	{
		List<BotsGroup> list = new List<BotsGroup>();
		foreach (BotsGroup botsGroup in this.HashSet_0)
		{
			if (botsGroup.MembersCount > 0)
			{
				list.Add(botsGroup);
			}
		}
		foreach (KeyValuePair<WildSpawnType, BotsGroup> keyValuePair in this.Data)
		{
			BotsGroup value = keyValuePair.Value;
			if (value != null && value.MembersCount > 0)
			{
				list.Add(value);
			}
		}
		return list;
	}

	// Token: 0x0600243C RID: 9276 RVA: 0x0030868C File Offset: 0x0030688C
	public HashSet<BotsGroup> GetGroups(bool notNull)
	{
		HashSet<BotsGroup> hashSet = new HashSet<BotsGroup>();
		foreach (WildSpawnType spawnType in BotsController.AllTypes)
		{
			BotsGroup botsGroup = this.Group(false, spawnType);
			if (botsGroup != null && (!notNull || botsGroup.MembersCount > 0))
			{
				hashSet.Add(botsGroup);
			}
		}
		foreach (BotsGroup botsGroup2 in this.HashSet_0)
		{
			if (botsGroup2 != null && (!notNull || botsGroup2.MembersCount > 0))
			{
				hashSet.Add(botsGroup2);
			}
		}
		return hashSet;
	}

	// Token: 0x0600243D RID: 9277 RVA: 0x00308738 File Offset: 0x00306938
	public void Set(EPlayerSide side, BotsGroup gr, bool bossOrFollower)
	{
		if (bossOrFollower)
		{
			this.HashSet_0.Add(gr);
			return;
		}
		WildSpawnType initialBotType = gr.InitialBotType;
		if (this.Data.ContainsKey(initialBotType))
		{
			this.Data[initialBotType] = gr;
			return;
		}
		this.Data.Add(initialBotType, gr);
	}

	// Token: 0x0600243E RID: 9278 RVA: 0x00308788 File Offset: 0x00306988
	public List<string> MessageInfo()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<WildSpawnType, BotsGroup> keyValuePair in this.Data)
		{
			BotsGroup value = keyValuePair.Value;
			if (value != null && value.MembersCount > 0)
			{
				list.Add(value.MessageInfo() + ";");
			}
		}
		return list;
	}

	// Token: 0x0600243F RID: 9279 RVA: 0x00308808 File Offset: 0x00306A08
	public string MessageInfoWide()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<WildSpawnType, BotsGroup> keyValuePair in this.Data)
		{
			BotsGroup value = keyValuePair.Value;
			if (value != null && value.MembersCount > 0)
			{
				stringBuilder.AppendLine(value.MessageInfoWide() + ";");
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06002440 RID: 9280 RVA: 0x0030888C File Offset: 0x00306A8C
	public void AddPlayer(IPlayer player)
	{
		if (this.HashSet_0 != null)
		{
			foreach (BotsGroup botsGroup in this.HashSet_0)
			{
				if (botsGroup.IsPlayerEnemy(player) || botsGroup.ForcedAggressiveForNewPlayers)
				{
					botsGroup.AddEnemy(player, EBotEnemyCause.addPlayerToBoss);
					botsGroup.AddEnemyGroupIfAllowed(player.GroupId, player.Side);
				}
				else
				{
					botsGroup.AddNeutral(player);
				}
			}
		}
		foreach (KeyValuePair<WildSpawnType, BotsGroup> keyValuePair in this.Data)
		{
			BotsGroup value = keyValuePair.Value;
			if (value != null)
			{
				if (value.IsPlayerEnemy(player) || value.ForcedAggressiveForNewPlayers)
				{
					value.AddEnemy(player, EBotEnemyCause.addPlayer);
					value.AddEnemyGroupIfAllowed(player.GroupId, player.Side);
				}
				else
				{
					value.AddNeutral(player);
				}
			}
		}
	}

	// Token: 0x06002441 RID: 9281 RVA: 0x0018F146 File Offset: 0x0018D346
	public void AddNoKey(BotsGroup gr)
	{
		this.List_0.Add(gr);
	}

	// Token: 0x06002442 RID: 9282 RVA: 0x003089A0 File Offset: 0x00306BA0
	public void AddBot(BotOwner bot, bool freeForAll)
	{
		foreach (KeyValuePair<WildSpawnType, BotsGroup> keyValuePair in this.Data)
		{
			BotsGroup value = keyValuePair.Value;
			if (value != null)
			{
				if (value == bot.BotsGroup)
				{
					value.AddMember(bot, false);
				}
				else if (value != bot.BotsGroup && (bot.Side != value.Side || freeForAll))
				{
					value.AddEnemy(bot, EBotEnemyCause.addBotAtGroup);
				}
			}
		}
		if (this.List_0.Count > 0)
		{
			foreach (BotsGroup botsGroup in this.List_0)
			{
				if ((bot.Side != botsGroup.Side || freeForAll) && !botsGroup.ContainsEnemy(bot))
				{
					botsGroup.AddEnemy(bot, EBotEnemyCause.addBotNoGroup);
				}
			}
		}
		if (freeForAll)
		{
			this.List_0.Add(bot.BotsGroup);
		}
	}

	// Token: 0x06002443 RID: 9283 RVA: 0x0018F154 File Offset: 0x0018D354
	public bool method_0(BotsGroup group, WildSpawnType spawnType)
	{
		return group.IsSuitable(spawnType);
	}

	// Token: 0x06002444 RID: 9284 RVA: 0x00308ABC File Offset: 0x00306CBC
	public void Dispose()
	{
		foreach (KeyValuePair<WildSpawnType, BotsGroup> keyValuePair in this.Data)
		{
			BotsGroup value = keyValuePair.Value;
			if (value != null)
			{
				value.Dispose();
			}
		}
		foreach (BotsGroup botsGroup in this.HashSet_0)
		{
			if (botsGroup != null)
			{
				botsGroup.Dispose();
			}
		}
		foreach (BotsGroup botsGroup2 in this.List_0)
		{
			if (botsGroup2 != null)
			{
				botsGroup2.Dispose();
			}
		}
		this.HashSet_0.Clear();
		this.List_0.Clear();
		this.Data.Clear();
	}

	// Token: 0x04001997 RID: 6551
	[NonSerialized]
	public List<BotsGroup> List_0 = new List<BotsGroup>();

	// Token: 0x04001998 RID: 6552
	[NonSerialized]
	public Dictionary<WildSpawnType, BotsGroup> Data;

	// Token: 0x04001999 RID: 6553
	[NonSerialized]
	public EPlayerSide[] EplayerSide_0;

	// Token: 0x0400199A RID: 6554
	[NonSerialized]
	public HashSet<BotsGroup> HashSet_0 = new HashSet<BotsGroup>();

	// Token: 0x0400199B RID: 6555
	[NonSerialized]
	public static WildSpawnType[] WildSpawnType_0 = (WildSpawnType[])Enum.GetValues(typeof(WildSpawnType));
}
