using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020001E1 RID: 481
public class DebugBotData : ScriptableObject
{
	// Token: 0x06000B17 RID: 2839 RVA: 0x00292D68 File Offset: 0x00290F68
	public static DebugBotData Load()
	{
		try
		{
			if (File.Exists("DebugBotData.txt"))
			{
				GClass405 data = JsonUtility.FromJson<GClass405>(File.ReadAllText("DebugBotData.txt"));
				DebugBotData debugBotData = ScriptableObject.CreateInstance<DebugBotData>();
				debugBotData.SetData(data);
				return debugBotData;
			}
		}
		catch (Exception ex)
		{
			string str = "Can't load Data ";
			Exception ex2 = ex;
			Debug.Log(str + ((ex2 != null) ? ex2.ToString() : null));
		}
		return null;
	}

	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x06000B18 RID: 2840 RVA: 0x0017D02C File Offset: 0x0017B22C
	public float BadShootOffset
	{
		get
		{
			return 3f;
		}
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x06000B19 RID: 2841 RVA: 0x0017D033 File Offset: 0x0017B233
	public static DebugBotData Instance
	{
		get
		{
			DebugBotData result;
			if ((result = DebugBotData.debugBotData_0) == null)
			{
				result = (DebugBotData.debugBotData_0 = DebugBotData.Load());
			}
			return result;
		}
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x06000B1A RID: 2842 RVA: 0x00292DD4 File Offset: 0x00290FD4
	public static bool UseDebugData
	{
		get
		{
			if (DebugBotData.bool_0)
			{
				return false;
			}
			DebugBotData instance = DebugBotData.Instance;
			int result;
			if (instance != null)
			{
				if ((result = (instance.useThisData ? 1 : 0)) != 0)
				{
					return result != 0;
				}
			}
			else
			{
				result = 0;
			}
			DebugBotData.bool_0 = true;
			return result != 0;
		}
	}

	// Token: 0x06000B1B RID: 2843 RVA: 0x0017D049 File Offset: 0x0017B249
	public void StartUseAutoRespawn(BotSpawner botSpawner, BotsClass bots, BotZoneGroupsDictionary groups)
	{
		this.botSpawner_0 = botSpawner;
		this.botZoneGroupsDictionary_0 = groups;
	}

	// Token: 0x06000B1C RID: 2844 RVA: 0x0017D059 File Offset: 0x0017B259
	public void InitMessage()
	{
		if (this.useThisData)
		{
			string message = "BE CARE!! USING DEBUG DATA. ЗАПУЩЕН ДЕБАЖНЫЙ РЕЖИМ БОТОВ. DEBUG MODE BOTS IS ON \n Если ты это видишь и не знаешь что это то скажи об этом комунить кто знает)  \n Если надо убрать в едиторе найди файл DebugBotData и нажми там UseThisData\n Если это видишь в билде то что бы отключить надо удалить файлик DebugBotData.txt\n To remove this in build delete file: DebugBotData.txt";
			Debug.LogWarning(message);
			Debug.LogError(message);
			Debug.Log(message);
		}
	}

	// Token: 0x06000B1D RID: 2845 RVA: 0x00292E0C File Offset: 0x0029100C
	public void Init(BotZone[] botZones = null)
	{
		if (this.useThisData)
		{
			this.waves = new List<WildSpawnWave>();
			this.bossWaves = new List<BossLocationSpawn>();
			if (this.autoRespawn)
			{
				foreach (WildSpawnWave wildSpawnWave in this.StartWaves)
				{
					WildSpawnWave wildSpawnWave2 = wildSpawnWave.Copy();
					this.waves.Add(wildSpawnWave2);
					wildSpawnWave2.slots_min = this.respawnCount;
					wildSpawnWave2.slots_max = this.respawnCount;
				}
				StaticManager.Instance.StaticUpdate += this.method_1;
			}
			else
			{
				foreach (WildSpawnWave wildSpawnWave3 in this.StartWaves)
				{
					WildSpawnWave item = wildSpawnWave3.Copy();
					this.waves.Add(item);
				}
				foreach (BossLocationSpawn bossLocationSpawn in this.BossStartWaves)
				{
					BossLocationSpawn item2 = bossLocationSpawn.Copy();
					this.bossWaves.Add(item2);
				}
			}
			if (this.evenlyDistribute)
			{
				if (botZones != null && botZones.Length != 0)
				{
					List<DebugBotData.Class128> list = new List<DebugBotData.Class128>();
					foreach (BotZone botZone in botZones)
					{
						DebugBotData.Class128 item3 = new DebugBotData.Class128
						{
							Zone = botZone,
							PosibleSlots = ((botZone.MaxPersons > 0) ? botZone.MaxPersons : 10)
						};
						list.Add(item3);
					}
					this.waves = this.method_0(list, this.waves);
					return;
				}
				Debug.LogError("Can't find zone to born!");
			}
		}
	}

	// Token: 0x06000B1E RID: 2846 RVA: 0x00292FE8 File Offset: 0x002911E8
	public void Serialize(string path = "DebugBotData.txt")
	{
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		File.Create(path).Dispose();
		string value = JsonUtility.ToJson(new GClass405(this), true);
		StreamWriter streamWriter = new StreamWriter(path);
		streamWriter.Write(value);
		streamWriter.Flush();
		streamWriter.Close();
	}

	// Token: 0x06000B1F RID: 2847 RVA: 0x00293034 File Offset: 0x00291234
	public void DebugActivateAllBots(bool val = true)
	{
		BotsController botsController = BotsController.FindBotControllerEditorOnly();
		this.ActivatedStatus = val;
		if (botsController != null)
		{
			foreach (BotOwner botOwner in botsController.Bots.BotOwners)
			{
				botOwner.StandBy.DebugActivate(this.ActivatedStatus);
			}
		}
	}

	// Token: 0x06000B20 RID: 2848 RVA: 0x002930A0 File Offset: 0x002912A0
	public void SetData(GClass405 result)
	{
		this.autoRespawn = result.autoRespawn;
		this.respawnCount = result.respawnCount;
		this.StartWaves = result.StartWaves;
		this.BossStartWaves = result.BossStartWaves;
		this.useThisData = result.useThisData;
		this.evenlyDistribute = result.evenlyDistribute;
		this.UseDebugWawes = result.useStartWaves;
		this.BadHearing = result.badHearing;
		this.BadVision = result.badVision;
		this.spawnInstantly = result.spawnInstantly;
		this.NoMinMax = result.NoMinMax;
		this.NoSleepMode = result.NoSleepMode;
		this.TrueAim = result.TrueAim;
		this.FreeForAllOverride = result.FreeForAllOverride;
		this.FreeForAll = result.FreeForAll;
		this.DebugBrain = result.UseDebugBrain;
		this.DebugBotDesition = result.DebugBotDesition;
		this.SummonSavages = result.SummonSavages;
		this.PhraseRequestAlwaysGood = result.PhraseRequestAlwaysGood;
	}

	// Token: 0x06000B21 RID: 2849 RVA: 0x00293194 File Offset: 0x00291394
	public List<WildSpawnWave> method_0(List<DebugBotData.Class128> zonesSpace, List<WildSpawnWave> wavesToCheck)
	{
		List<WildSpawnWave> list = new List<WildSpawnWave>();
		int num = zonesSpace.Sum(new Func<DebugBotData.Class128, int>(DebugBotData.Class129.class129_0.method_0));
		foreach (WildSpawnWave wildSpawnWave in wavesToCheck)
		{
			int slots_max = wildSpawnWave.slots_max;
			DebugBotData.Class128 @class = null;
			foreach (DebugBotData.Class128 class2 in zonesSpace)
			{
				if (class2.PosibleSlots > slots_max)
				{
					@class = class2;
					break;
				}
			}
			if (@class == null)
			{
				int num2 = wildSpawnWave.slots_max;
				List<BotZone> list2 = new List<BotZone>();
				using (List<DebugBotData.Class128>.Enumerator enumerator2 = zonesSpace.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						DebugBotData.Class128 class3 = enumerator2.Current;
						if (num2 == 0)
						{
							break;
						}
						WildSpawnWave wildSpawnWave2 = wildSpawnWave.Copy();
						list.Add(wildSpawnWave2);
						wildSpawnWave2.SpawnPoints = class3.Zone.name;
						if (class3.PosibleSlots > num2)
						{
							wildSpawnWave2.slots_min = (wildSpawnWave2.slots_max = num2);
							class3.PosibleSlots -= num2;
							num2 = 0;
							break;
						}
						num2 -= class3.PosibleSlots;
						wildSpawnWave2.slots_max = (wildSpawnWave2.slots_min = class3.PosibleSlots);
						class3.PosibleSlots = 0;
						list2.Add(class3.Zone);
					}
					goto IL_27D;
				}
				List<BotZone>.Enumerator enumerator3;
				try
				{
					IL_1A3:
					while (enumerator3.MoveNext())
					{
						DebugBotData.Class130 class4 = new DebugBotData.Class130();
						class4.botZone = enumerator3.Current;
						zonesSpace.RemoveAll(new Predicate<DebugBotData.Class128>(class4.method_0));
					}
				}
				finally
				{
					((IDisposable)enumerator3).Dispose();
				}
				if (num2 > 0)
				{
					for (int i = 0; i < num2; i++)
					{
						WildSpawnWave wildSpawnWave3 = list.RandomElement<WildSpawnWave>();
						wildSpawnWave3.slots_min = ++wildSpawnWave3.slots_max;
					}
					int num3 = wavesToCheck.Sum(new Func<WildSpawnWave, int>(DebugBotData.Class129.class129_0.method_1));
					Debug.LogError(string.Format("CAN SPAWN THIS COUNT OF BOTS AT THIS MAP. THIS IS IMPOSIBLE!!!!! HOW TO FIX: add patrols || remove bots || change map || don't do this   MaxBots:{0}  YourCount:{1}   ", num, num3) + string.Format(" Bots without place:{0}. this map does not support this number of bots. ", num2));
					continue;
				}
				continue;
				IL_27D:
				enumerator3 = list2.GetEnumerator();
				goto IL_1A3;
			}
			@class.PosibleSlots -= slots_max;
			wildSpawnWave.SpawnPoints = @class.Zone.name;
			list.Add(wildSpawnWave);
		}
		return list;
	}

	// Token: 0x06000B22 RID: 2850 RVA: 0x002934A4 File Offset: 0x002916A4
	public void method_1()
	{
		if (this.float_1 > Time.time)
		{
			this.float_1 = 1f + Time.time;
			foreach (KeyValuePair<BotZone, GClass575> keyValuePair in this.botZoneGroupsDictionary_0)
			{
				foreach (BotsGroup botsGroup in keyValuePair.Value.GetAllGroupsDebug())
				{
					if (botsGroup != null && botsGroup.MembersCount < this.respawnCount && botsGroup.MembersCount > 0)
					{
						this.botSpawner_0.method_2(botsGroup.Side, keyValuePair.Key, WildSpawnType.assault, BotDifficulty.normal, false).HandleExceptions();
					}
				}
			}
		}
	}

	// Token: 0x04000937 RID: 2359
	private const string string_0 = "DebugBotData.txt";

	// Token: 0x04000938 RID: 2360
	private const float float_0 = 1f;

	// Token: 0x04000939 RID: 2361
	private static DebugBotData debugBotData_0;

	// Token: 0x0400093A RID: 2362
	private static bool bool_0;

	// Token: 0x0400093B RID: 2363
	[SerializeField]
	public List<WildSpawnWave> StartWaves = new List<WildSpawnWave>();

	// Token: 0x0400093C RID: 2364
	[SerializeField]
	public List<BossLocationSpawn> BossStartWaves = new List<BossLocationSpawn>();

	// Token: 0x0400093D RID: 2365
	public GizmosConfig Gizmos;

	// Token: 0x0400093E RID: 2366
	public bool autoRespawn;

	// Token: 0x0400093F RID: 2367
	public bool evenlyDistribute;

	// Token: 0x04000940 RID: 2368
	public bool spawnInstantly;

	// Token: 0x04000941 RID: 2369
	public bool localProfiles;

	// Token: 0x04000942 RID: 2370
	public bool AnySideBornUse;

	// Token: 0x04000943 RID: 2371
	public bool DebugBrain;

	// Token: 0x04000944 RID: 2372
	public DebugBotDesition DebugBotDesition;

	// Token: 0x04000945 RID: 2373
	public DebugBotTactic DebugBotTactic;

	// Token: 0x04000946 RID: 2374
	public bool BadShooting;

	// Token: 0x04000947 RID: 2375
	public bool UseDebugWawes;

	// Token: 0x04000948 RID: 2376
	public int respawnCount;

	// Token: 0x04000949 RID: 2377
	public int MaxBotsCount;

	// Token: 0x0400094A RID: 2378
	public int SummonSavages;

	// Token: 0x0400094B RID: 2379
	public bool BadVision;

	// Token: 0x0400094C RID: 2380
	public bool BadHearing;

	// Token: 0x0400094D RID: 2381
	public bool NoShoot;

	// Token: 0x0400094E RID: 2382
	public bool BadShootingAsCount;

	// Token: 0x0400094F RID: 2383
	public bool MaxAgression;

	// Token: 0x04000950 RID: 2384
	public bool NoMinMax;

	// Token: 0x04000951 RID: 2385
	public bool DebugCoverLogs;

	// Token: 0x04000952 RID: 2386
	public bool NoReciol;

	// Token: 0x04000953 RID: 2387
	public bool FreeForAll;

	// Token: 0x04000954 RID: 2388
	public bool FreeForAllOverride;

	// Token: 0x04000955 RID: 2389
	public bool DrawColorCanShoot;

	// Token: 0x04000956 RID: 2390
	public bool DrawColorLinesWeight;

	// Token: 0x04000957 RID: 2391
	public bool NoArmorToPower;

	// Token: 0x04000958 RID: 2392
	public bool GoodShooting;

	// Token: 0x04000959 RID: 2393
	public bool NoSleepMode;

	// Token: 0x0400095A RID: 2394
	public bool LoadSettingsFromCode;

	// Token: 0x0400095B RID: 2395
	public bool DebugMalfunctions;

	// Token: 0x0400095C RID: 2396
	public bool AlwaysSprint;

	// Token: 0x0400095D RID: 2397
	public bool SprintOverride;

	// Token: 0x0400095E RID: 2398
	public bool CheckStuck;

	// Token: 0x0400095F RID: 2399
	public float SprintSpeed = 1f;

	// Token: 0x04000960 RID: 2400
	public bool IgnoreBackendHostilitySettings;

	// Token: 0x04000961 RID: 2401
	public bool useThisData;

	// Token: 0x04000962 RID: 2402
	[HideInInspector]
	public List<WildSpawnWave> waves = new List<WildSpawnWave>();

	// Token: 0x04000963 RID: 2403
	[HideInInspector]
	public List<BossLocationSpawn> bossWaves = new List<BossLocationSpawn>();

	// Token: 0x04000964 RID: 2404
	public bool NoZoneBlocks;

	// Token: 0x04000965 RID: 2405
	public bool NoRoleBlocks = true;

	// Token: 0x04000966 RID: 2406
	public bool NoGrenadeOffset;

	// Token: 0x04000967 RID: 2407
	public bool NoGrenadeThrow;

	// Token: 0x04000968 RID: 2408
	public bool TrueAim;

	// Token: 0x04000969 RID: 2409
	public DebugLook DebugRaysSystem;

	// Token: 0x0400096A RID: 2410
	public bool NoStopServer;

	// Token: 0x0400096B RID: 2411
	public bool AlwaysLayWhenDanger;

	// Token: 0x0400096C RID: 2412
	public bool IgnoreBotLimits;

	// Token: 0x0400096D RID: 2413
	public bool UseDebugMoverObject;

	// Token: 0x0400096E RID: 2414
	public bool ActivatedStatus = true;

	// Token: 0x0400096F RID: 2415
	public bool PhraseRequestAlwaysGood;

	// Token: 0x04000970 RID: 2416
	private BotSpawner botSpawner_0;

	// Token: 0x04000971 RID: 2417
	private BotZoneGroupsDictionary botZoneGroupsDictionary_0;

	// Token: 0x04000972 RID: 2418
	private float float_1;

	// Token: 0x04000973 RID: 2419
	public bool StartWithNoPlayers;

	// Token: 0x02002230 RID: 8752
	public class Class128
	{
		// Token: 0x0400D016 RID: 53270
		public BotZone Zone;

		// Token: 0x0400D017 RID: 53271
		public int PosibleSlots;
	}

	// Token: 0x02002231 RID: 8753
	[CompilerGenerated]
	[Serializable]
	public class Class129
	{
		// Token: 0x06010DA7 RID: 69031 RVA: 0x0022F3C8 File Offset: 0x0022D5C8
		public int method_0(DebugBotData.Class128 x)
		{
			return x.PosibleSlots;
		}

		// Token: 0x06010DA8 RID: 69032 RVA: 0x0022F3D0 File Offset: 0x0022D5D0
		public int method_1(WildSpawnWave x)
		{
			return x.slots_max;
		}

		// Token: 0x0400D018 RID: 53272
		public static readonly DebugBotData.Class129 class129_0 = new DebugBotData.Class129();

		// Token: 0x0400D019 RID: 53273
		public static Func<DebugBotData.Class128, int> func_0;

		// Token: 0x0400D01A RID: 53274
		public static Func<WildSpawnWave, int> func_1;
	}

	// Token: 0x02002232 RID: 8754
	[CompilerGenerated]
	public class Class130
	{
		// Token: 0x06010DAA RID: 69034 RVA: 0x0022F3E0 File Offset: 0x0022D5E0
		public bool method_0(DebugBotData.Class128 x)
		{
			return x.Zone == this.botZone;
		}

		// Token: 0x0400D01B RID: 53275
		public BotZone botZone;
	}
}
