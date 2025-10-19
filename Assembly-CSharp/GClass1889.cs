using System;
using System.Collections.Generic;
using EFT;
using JetBrains.Annotations;

// Token: 0x02000593 RID: 1427
public class GClass1889 : BotSpawner
{
	// Token: 0x06002E92 RID: 11922 RVA: 0x0032D4D4 File Offset: 0x0032B6D4
	public GClass1889([NotNull] IBotCreator botCreator, [NotNull] IBotGame game, [NotNull] BotZone[] botZones, [NotNull] BotsClass bots, [NotNull] ISpawnSystem spawnSystem, int maxBots, bool freeForAll, [NotNull] Dictionary<PatrolPoint, BotZone> allZonesPatrols, string openZones) : base(botCreator, game, botZones, bots, spawnSystem, maxBots, freeForAll, allZonesPatrols, openZones)
	{
	}

	// Token: 0x06002E93 RID: 11923 RVA: 0x0032D4F8 File Offset: 0x0032B6F8
	public override GClass1884 TrySpawnFreeInner(BotCreationDataClass data, bool newWave, Action<GClass1884> callback)
	{
		int count = data.Count;
		Dictionary<BotZone, float> dictionary = new Dictionary<BotZone, float>();
		if (this.AllPlayers.Count > 0)
		{
			using (List<Player>.Enumerator enumerator = this.AllPlayers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Player player = enumerator.Current;
					Dictionary<PatrolPoint, BotZone> testingZones = data.IsValidSpawnType(WildSpawnType.marksman) ? this.ZonesPatrolsSnipe : this.ZonesPatrols;
					float num;
					BotZone closestZone = base.GetClosestZone(player.Position, testingZones, out num);
					if (closestZone != null)
					{
						if (dictionary.ContainsKey(closestZone))
						{
							float num2 = dictionary[closestZone];
							if (num < num2)
							{
								dictionary[closestZone] = num;
							}
						}
						else
						{
							dictionary.Add(closestZone, num);
						}
					}
				}
				goto IL_E5;
			}
		}
		foreach (BotZone key in this.OpenedZones)
		{
			dictionary.Add(key, 1f);
		}
		IL_E5:
		int num3 = 0;
		int num5;
		if (count >= dictionary.Count)
		{
			int count2 = dictionary.Count;
			int num4 = count / dictionary.Count;
			num5 = count - num4;
			using (Dictionary<BotZone, float>.Enumerator enumerator2 = dictionary.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					KeyValuePair<BotZone, float> keyValuePair = enumerator2.Current;
					int num6 = num4;
					if (num5 > 0)
					{
						num5--;
						num6++;
					}
					BotCreationDataClass botCreationDataClass = data.Separate(num6);
					GClass1884 gclass = base.TryToSpawnInZoneInner(keyValuePair.Key, botCreationDataClass, botCreationDataClass.Count, true, newWave, null, false);
					if (gclass != null && gclass.Count > 0)
					{
						num3 += gclass.Count;
					}
				}
				goto IL_1FD;
			}
		}
		num5 = count;
		foreach (KeyValuePair<BotZone, float> keyValuePair2 in dictionary)
		{
			if (num5 > 0)
			{
				num5--;
				BotCreationDataClass botCreationDataClass2 = data.Separate(1);
				GClass1884 gclass2 = base.TryToSpawnInZoneInner(keyValuePair2.Key, botCreationDataClass2, botCreationDataClass2.Count, true, newWave, null, false);
				if (gclass2 != null && gclass2.Count > 0)
				{
					num3 += gclass2.Count;
				}
			}
		}
		IL_1FD:
		if (num3 > 0)
		{
			return new GClass1884(null, num3, data, callback);
		}
		return null;
	}
}
