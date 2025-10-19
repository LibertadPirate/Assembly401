using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000582 RID: 1410
public class GClass678
{
	// Token: 0x06002DD4 RID: 11732 RVA: 0x0032BDC0 File Offset: 0x00329FC0
	public void Init(BotSpawner botSpawner, Dictionary<PatrolPoint, BotZone> zonePatrols)
	{
		this.Bool_0 = true;
		this.BotSpawner_0 = botSpawner;
		this.BotSpawner_0.OnBotCreated += this.method_3;
		this.BotSpawner_0.OnBotRemoved += this.method_4;
		this.BotSpawner_0.OnSpawnedWave += this.method_0;
		this.Dictionary_1 = zonePatrols;
	}

	// Token: 0x06002DD5 RID: 11733 RVA: 0x00195476 File Offset: 0x00193676
	public void method_0(GClass1888 obj)
	{
		if (this.Dictionary_0.ContainsKey(obj.BotZone))
		{
			this.Dictionary_0[obj.BotZone] = obj;
			return;
		}
		this.Dictionary_0.Add(obj.BotZone, obj);
	}

	// Token: 0x06002DD6 RID: 11734 RVA: 0x0032BE28 File Offset: 0x0032A028
	public BotZone method_1()
	{
		float num = float.MaxValue;
		PatrolPoint key = null;
		for (int i = 0; i < this.BotSpawner_0.PlayersCount; i++)
		{
			Player player = this.BotSpawner_0.GetPlayer(i);
			float num2;
			PatrolPoint patrolPoint = this.method_2(player, out num2);
			if (num2 < num)
			{
				num = num2;
				key = patrolPoint;
			}
		}
		return this.Dictionary_1[key];
	}

	// Token: 0x06002DD7 RID: 11735 RVA: 0x0032BE84 File Offset: 0x0032A084
	public PatrolPoint method_2(Player testedPlayer, out float dist)
	{
		float num = float.MaxValue;
		PatrolPoint result = null;
		foreach (KeyValuePair<PatrolPoint, BotZone> keyValuePair in this.Dictionary_1)
		{
			float sqrMagnitude = (keyValuePair.Key.transform.position - testedPlayer.Position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = keyValuePair.Key;
			}
		}
		dist = num;
		return result;
	}

	// Token: 0x06002DD8 RID: 11736 RVA: 0x001954B0 File Offset: 0x001936B0
	public void method_3(BotOwner obj)
	{
	}

	// Token: 0x06002DD9 RID: 11737 RVA: 0x0032BF14 File Offset: 0x0032A114
	public void method_4(BotOwner obj)
	{
		BotZone botZone = this.method_1();
		if (this.Dictionary_0.ContainsKey(botZone))
		{
			GClass1888 gclass = this.Dictionary_0[botZone];
			int count = gclass.Count;
			if (this.BotSpawner_0.Groups.ContainsKey(botZone))
			{
				HashSet<BotsGroup> groups = this.BotSpawner_0.Groups[botZone].GetGroups(true);
				int num = 0;
				foreach (BotsGroup group in groups)
				{
					num += this.method_5(group);
				}
				num += this.BotSpawner_0.BotsDelayed;
				if (num < count)
				{
					int spawnCount = count - num;
					BotCreationDataClass data = gclass.Data.Separate(spawnCount);
					this.BotSpawner_0.TryToSpawnInZoneAndDelay(botZone, data, true, false, null, false);
					return;
				}
			}
		}
		else
		{
			Debug.LogError("Error can't find zone wave to check");
		}
	}

	// Token: 0x06002DDA RID: 11738 RVA: 0x0032C008 File Offset: 0x0032A208
	public int method_5(BotsGroup group)
	{
		int num = 0;
		for (int i = 0; i < group.MembersCount; i++)
		{
			if (!group.Member(i).IsDead)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06002DDB RID: 11739 RVA: 0x0032C03C File Offset: 0x0032A23C
	public void Dispose()
	{
		if (this.Bool_0)
		{
			this.BotSpawner_0.OnBotCreated -= this.method_3;
			this.BotSpawner_0.OnBotRemoved -= this.method_4;
			this.BotSpawner_0.OnSpawnedWave -= this.method_0;
		}
	}

	// Token: 0x04002488 RID: 9352
	[NonSerialized]
	public Dictionary<BotZone, GClass1888> Dictionary_0 = new Dictionary<BotZone, GClass1888>();

	// Token: 0x04002489 RID: 9353
	[NonSerialized]
	public BotSpawner BotSpawner_0;

	// Token: 0x0400248A RID: 9354
	[NonSerialized]
	public Dictionary<PatrolPoint, BotZone> Dictionary_1 = new Dictionary<PatrolPoint, BotZone>();

	// Token: 0x0400248B RID: 9355
	[NonSerialized]
	public bool Bool_0;
}
