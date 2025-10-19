using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using JetBrains.Annotations;

// Token: 0x02000594 RID: 1428
public class GClass1890 : BotSpawner
{
	// Token: 0x06002E94 RID: 11924 RVA: 0x0032D73C File Offset: 0x0032B93C
	public GClass1890([NotNull] IBotCreator botCreator, [NotNull] IBotGame game, [NotNull] BotZone[] botZones, [NotNull] BotsClass bots, [NotNull] ISpawnSystem spawnSystem, int maxBots, bool freeForAll, [NotNull] Dictionary<PatrolPoint, BotZone> allZonesPatrols, string openZones) : base(botCreator, game, botZones, bots, spawnSystem, maxBots, freeForAll, allZonesPatrols, openZones)
	{
	}

	// Token: 0x06002E95 RID: 11925 RVA: 0x0032D760 File Offset: 0x0032B960
	public override GClass1884 TrySpawnFreeInner(BotCreationDataClass data, bool newWave, Action<GClass1884> callback)
	{
		if (data.SpawnStopped)
		{
			return null;
		}
		GClass1884 result = null;
		bool flag = data.IsValidSpawnType(WildSpawnType.marksman);
		int num;
		Dictionary<BotZone, int> dictionary = this.method_14(flag, out num);
		Dictionary<BotZone, float> dictionary2 = new Dictionary<BotZone, float>();
		int count = data.Count;
		Dictionary<PatrolPoint, BotZone> testingZones = flag ? this.ZonesPatrolsSnipe : this.ZonesPatrols;
		if (this.AllPlayers.Count > 0)
		{
			using (List<Player>.Enumerator enumerator = this.AllPlayers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Player player = enumerator.Current;
					float num2;
					BotZone closestZone = base.GetClosestZone(player.Position, testingZones, out num2);
					if (closestZone != null)
					{
						if (dictionary2.ContainsKey(closestZone))
						{
							float num3 = dictionary2[closestZone];
							if (num2 < num3)
							{
								dictionary2[closestZone] = num2;
							}
						}
						else if (dictionary.ContainsKey(closestZone))
						{
							dictionary2.Add(closestZone, num2);
						}
					}
				}
				goto IL_118;
			}
		}
		foreach (BotZone key in this.AllBotZones)
		{
			if (dictionary.ContainsKey(key))
			{
				dictionary2.Add(key, 1f);
			}
		}
		IL_118:
		if (data.SpawnParams != null && data.SpawnParams.ShallBeGroup != null && data.SpawnParams.ShallBeGroup.Group)
		{
			base.TryToSpawnInZoneAndDelay(dictionary2.FirstOrDefault<KeyValuePair<BotZone, float>>().Key, data, true, true, null, false);
			return null;
		}
		if (count >= dictionary2.Count && count >= num)
		{
			int num4 = 0;
			foreach (KeyValuePair<BotZone, float> keyValuePair in dictionary2)
			{
				num4++;
				Dictionary<BotZone, int> dictionary3 = dictionary;
				BotZone key2 = keyValuePair.Key;
				int i = dictionary3[key2];
				dictionary3[key2] = i - 1;
				num--;
				BotCreationDataClass data2 = data.Separate(1);
				base.TryToSpawnInZoneAndDelay(keyValuePair.Key, data2, true, newWave, null, false);
			}
			List<BotZone> list = new List<BotZone>();
			foreach (KeyValuePair<BotZone, int> keyValuePair2 in dictionary)
			{
				if (keyValuePair2.Value <= 0)
				{
					list.Add(keyValuePair2.Key);
				}
			}
			foreach (BotZone key3 in list)
			{
				dictionary.Remove(key3);
				dictionary2.Remove(key3);
			}
			int num5 = count - num4;
			if (num5 > num)
			{
				int count2 = num5 - num;
				result = new GClass1884(null, count2, data, callback);
				num5 = num;
			}
			if (dictionary.Count > 0)
			{
				for (int j = 0; j < num5; j++)
				{
					BotZone botZone = dictionary.Keys.RandomElement<BotZone>();
					if (botZone != null)
					{
						num4--;
						Dictionary<BotZone, int> dictionary4 = dictionary;
						BotZone key2 = botZone;
						int i = dictionary4[key2];
						dictionary4[key2] = i - 1;
						if (dictionary[botZone] <= 0)
						{
							dictionary.Remove(botZone);
						}
					}
					BotCreationDataClass data3 = data.Separate(1);
					base.TryToSpawnInZoneAndDelay(botZone, data3, true, newWave, null, false);
				}
			}
			return result;
		}
		int num6 = count;
		int num7 = 0;
		while (num7 < count && dictionary.Count > 0)
		{
			BotZone botZone2 = dictionary.Keys.RandomElement<BotZone>();
			if (botZone2 != null)
			{
				Dictionary<BotZone, int> dictionary5 = dictionary;
				BotZone key2 = botZone2;
				int i = dictionary5[key2];
				dictionary5[key2] = i - 1;
				if (dictionary[botZone2] <= 0)
				{
					dictionary.Remove(botZone2);
				}
			}
			num6--;
			BotCreationDataClass data4 = data.Separate(1);
			base.TryToSpawnInZoneAndDelay(botZone2, data4, true, newWave, null, false);
			num7++;
		}
		if (num6 > 0)
		{
			result = new GClass1884(null, num6, data, callback);
			return result;
		}
		return null;
	}

	// Token: 0x06002E96 RID: 11926 RVA: 0x0032DB4C File Offset: 0x0032BD4C
	public Dictionary<BotZone, int> method_14(bool isSniper, out int totalSum)
	{
		Dictionary<BotZone, int> dictionary = new Dictionary<BotZone, int>();
		totalSum = 0;
		foreach (BotZone botZone in this.AllBotZones)
		{
			if (isSniper == botZone.SnipeZone)
			{
				int num = (botZone.MaxPersons > 0) ? botZone.MaxPersons : 10;
				int count = this.Bots.GetListByZone(botZone).Count;
				int num2 = num - count;
				if (num2 > 0)
				{
					totalSum += num2;
					dictionary.Add(botZone, num2);
				}
			}
		}
		return dictionary;
	}
}
