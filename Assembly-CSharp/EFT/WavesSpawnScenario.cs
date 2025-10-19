using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000FF0 RID: 4080
	public class WavesSpawnScenario : MonoBehaviour
	{
		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x06007E6C RID: 32364 RVA: 0x001CC682 File Offset: 0x001CA882
		// (set) Token: 0x06007E6D RID: 32365 RVA: 0x001CC68A File Offset: 0x001CA88A
		public BotWaveDataClass[] SpawnWaves { get; set; }

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x06007E6E RID: 32366 RVA: 0x001CC693 File Offset: 0x001CA893
		// (set) Token: 0x06007E6F RID: 32367 RVA: 0x001CC69B File Offset: 0x001CA89B
		public bool Enabled { get; set; }

		// Token: 0x06007E70 RID: 32368 RVA: 0x00470418 File Offset: 0x0046E618
		public static WavesSpawnScenario smethod_0(GameObject game, WildSpawnWave[] waves, Func<BotWaveDataClass, Task> spawnAction, LocationSettingsClass.Location location = null)
		{
			MinMaxBots[] minMaxBots = (location != null) ? location.MinMaxBots : new MinMaxBots[0];
			BotLocationModifier botLocationModifier = (location != null) ? location.BotLocationModifier : new BotLocationModifier();
			WavesSpawnScenario wavesSpawnScenario = game.gameObject.AddComponent<WavesSpawnScenario>();
			WavesSpawnScenario.smethod_1(wavesSpawnScenario.dictionary_0, minMaxBots);
			bool flag = location != null && location.OldSpawn;
			if (DebugBotData.UseDebugData && DebugBotData.Instance.waves.Count > 0)
			{
				flag = true;
			}
			if (flag)
			{
				wavesSpawnScenario.Init(waves);
			}
			wavesSpawnScenario.func_0 = spawnAction;
			wavesSpawnScenario.BotLocationModifier = botLocationModifier;
			if (waves.Sum(new Func<WildSpawnWave, int>(WavesSpawnScenario.Class1155.class1155_0.method_0)) != 0)
			{
			}
			return wavesSpawnScenario;
		}

		// Token: 0x06007E71 RID: 32369 RVA: 0x004704C8 File Offset: 0x0046E6C8
		public static void smethod_1(Dictionary<WildSpawnType, int> minCounts, MinMaxBots[] minMaxBots)
		{
			WildSpawnType[] allTypes = BotsController.AllTypes;
			for (int i = 0; i < allTypes.Length; i++)
			{
				WavesSpawnScenario.Class1156 @class = new WavesSpawnScenario.Class1156();
				@class.wildSpawnType = allTypes[i];
				if (minMaxBots == null)
				{
					minCounts.Add(@class.wildSpawnType, 0);
				}
				else
				{
					MinMaxBots minMaxBots2 = minMaxBots.FirstOrDefault(new Func<MinMaxBots, bool>(@class.method_0));
					if (minMaxBots2 == null)
					{
						minCounts.Add(@class.wildSpawnType, 0);
					}
					else
					{
						minCounts.Add(@class.wildSpawnType, minMaxBots2.min);
					}
				}
			}
		}

		// Token: 0x06007E72 RID: 32370 RVA: 0x00470544 File Offset: 0x0046E744
		public void Init(WildSpawnWave[] waves)
		{
			this.Enabled = true;
			foreach (WildSpawnWave wildSpawnWave in waves)
			{
				if (wildSpawnWave.WildSpawnType == WildSpawnType.marksman || wildSpawnWave.WildSpawnType != WildSpawnType.assault)
				{
				}
			}
			this.method_0(waves, WildSpawnType.marksman);
			this.method_0(waves, WildSpawnType.assault);
			BotWaveDataClass[] spawnWaves;
			if (waves != null)
			{
				spawnWaves = waves.Select(new Func<WildSpawnWave, BotWaveDataClass>(this.method_1)).OrderBy(new Func<BotWaveDataClass, float>(WavesSpawnScenario.Class1155.class1155_0.method_1)).ToArray<BotWaveDataClass>();
			}
			else
			{
				spawnWaves = new BotWaveDataClass[0];
			}
			this.SpawnWaves = spawnWaves;
			BotWaveDataClass[] spawnWaves2 = this.SpawnWaves;
			for (int i = 0; i < spawnWaves2.Length; i++)
			{
			}
		}

		// Token: 0x06007E73 RID: 32371 RVA: 0x004705F0 File Offset: 0x0046E7F0
		public void method_0(WildSpawnWave[] waves, WildSpawnType type)
		{
			WavesSpawnScenario.Class1157 @class = new WavesSpawnScenario.Class1157();
			@class.type = type;
			if (DebugBotData.UseDebugData && DebugBotData.Instance.NoMinMax)
			{
				return;
			}
			int num = waves.Sum(new Func<WildSpawnWave, int>(@class.method_0));
			int num2 = this.dictionary_0[@class.type];
			if (num < num2)
			{
				int num3 = num2 - num;
				if (waves.Length <= num3)
				{
					using (IEnumerator<WildSpawnWave> enumerator = waves.RandomElement(num3).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							WildSpawnWave wildSpawnWave = enumerator.Current;
							wildSpawnWave.slots_min++;
							if (wildSpawnWave.slots_max < wildSpawnWave.slots_min)
							{
								wildSpawnWave.slots_max = wildSpawnWave.slots_min;
							}
						}
						return;
					}
				}
				int num4 = num3 / waves.Length;
				foreach (WildSpawnWave wildSpawnWave2 in waves)
				{
					wildSpawnWave2.slots_min += num4;
					if (wildSpawnWave2.slots_max < wildSpawnWave2.slots_min)
					{
						wildSpawnWave2.slots_max = wildSpawnWave2.slots_min;
					}
				}
			}
		}

		// Token: 0x06007E74 RID: 32372 RVA: 0x00470714 File Offset: 0x0046E914
		public Task Run(EBotsSpawnMode spawnMode = EBotsSpawnMode.Anyway)
		{
			WavesSpawnScenario.Struct291 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.wavesSpawnScenario_0 = this;
			@struct.spawnMode = spawnMode;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<WavesSpawnScenario.Struct291>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007E75 RID: 32373 RVA: 0x00470760 File Offset: 0x0046E960
		public void Stop()
		{
			foreach (GClass641.IBotTimer botTimer in this.list_0)
			{
				botTimer.Stop(false);
			}
		}

		// Token: 0x06007E77 RID: 32375 RVA: 0x004707B4 File Offset: 0x0046E9B4
		[CompilerGenerated]
		public BotWaveDataClass method_1(WildSpawnWave wave)
		{
			int botsCount = GClass856.RandomInclude(wave.slots_min, wave.slots_max);
			BotWaveDataClass botWaveDataClass = new BotWaveDataClass
			{
				Time = (float)UnityEngine.Random.Range(wave.time_min, wave.time_max),
				BotsCount = botsCount,
				Difficulty = wave.GetDifficulty(),
				WildSpawnType = wave.WildSpawnType,
				SpawnAreaName = wave.SpawnPoints,
				Side = wave.BotSide,
				IsPlayers = wave.isPlayers,
				ChanceGroup = wave.ChanceGroup,
				KeepZoneOnSpawn = wave.KeepZoneOnSpawn
			};
			WaveInfoClass item = new WaveInfoClass(botWaveDataClass.BotsCount, botWaveDataClass.WildSpawnType, botWaveDataClass.Difficulty);
			this.BotsCountProfiles.Add(item);
			return botWaveDataClass;
		}

		// Token: 0x04006B23 RID: 27427
		public BotLocationModifier BotLocationModifier;

		// Token: 0x04006B24 RID: 27428
		private readonly List<GClass641.IBotTimer> list_0 = new List<GClass641.IBotTimer>();

		// Token: 0x04006B25 RID: 27429
		private Func<BotWaveDataClass, Task> func_0;

		// Token: 0x04006B26 RID: 27430
		private Dictionary<WildSpawnType, int> dictionary_0 = new Dictionary<WildSpawnType, int>();

		// Token: 0x04006B27 RID: 27431
		public readonly List<WaveInfoClass> BotsCountProfiles = new List<WaveInfoClass>();

		// Token: 0x04006B28 RID: 27432
		[CompilerGenerated]
		private BotWaveDataClass[] gclass1880_0;

		// Token: 0x04006B29 RID: 27433
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x02002935 RID: 10549
		[CompilerGenerated]
		[Serializable]
		public class Class1155
		{
			// Token: 0x06012240 RID: 74304 RVA: 0x0023D4AB File Offset: 0x0023B6AB
			public int method_0(WildSpawnWave x)
			{
				return x.slots_max;
			}

			// Token: 0x06012241 RID: 74305 RVA: 0x0023D4B3 File Offset: 0x0023B6B3
			public float method_1(BotWaveDataClass wave)
			{
				return wave.Time;
			}

			// Token: 0x0400EC53 RID: 60499
			public static readonly WavesSpawnScenario.Class1155 class1155_0 = new WavesSpawnScenario.Class1155();

			// Token: 0x0400EC54 RID: 60500
			public static Func<WildSpawnWave, int> func_0;

			// Token: 0x0400EC55 RID: 60501
			public static Func<BotWaveDataClass, float> func_1;
		}

		// Token: 0x02002936 RID: 10550
		[CompilerGenerated]
		public class Class1156
		{
			// Token: 0x06012243 RID: 74307 RVA: 0x0023D4C3 File Offset: 0x0023B6C3
			public bool method_0(MinMaxBots x)
			{
				return x.WildSpawnType == this.wildSpawnType;
			}

			// Token: 0x0400EC56 RID: 60502
			public WildSpawnType wildSpawnType;
		}

		// Token: 0x02002937 RID: 10551
		[CompilerGenerated]
		public class Class1157
		{
			// Token: 0x06012245 RID: 74309 RVA: 0x0023D4DB File Offset: 0x0023B6DB
			public int method_0(WildSpawnWave x)
			{
				if (x.WildSpawnType != this.type)
				{
					return 0;
				}
				return x.slots_min;
			}

			// Token: 0x0400EC57 RID: 60503
			public WildSpawnType type;
		}

		// Token: 0x02002938 RID: 10552
		[CompilerGenerated]
		public class Class1158
		{
			// Token: 0x06012247 RID: 74311 RVA: 0x0023D4FB File Offset: 0x0023B6FB
			public void method_0()
			{
				this.wavesSpawnScenario_0.list_0.Remove(this.timer);
				this.wavesSpawnScenario_0.func_0(this.spawnWave).HandleExceptions();
			}

			// Token: 0x0400EC58 RID: 60504
			public BotWaveDataClass spawnWave;

			// Token: 0x0400EC59 RID: 60505
			public GClass641.IBotTimer timer;

			// Token: 0x0400EC5A RID: 60506
			public WavesSpawnScenario wavesSpawnScenario_0;
		}
	}
}
