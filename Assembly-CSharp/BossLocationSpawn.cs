using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020004A8 RID: 1192
[Serializable]
public class BossLocationSpawn
{
	// Token: 0x170006E2 RID: 1762
	// (get) Token: 0x0600285E RID: 10334 RVA: 0x001918B1 File Offset: 0x0018FAB1
	// (set) Token: 0x0600285F RID: 10335 RVA: 0x001918B9 File Offset: 0x0018FAB9
	public WildSpawnType BossType { get; set; }

	// Token: 0x170006E3 RID: 1763
	// (get) Token: 0x06002860 RID: 10336 RVA: 0x001918C2 File Offset: 0x0018FAC2
	// (set) Token: 0x06002861 RID: 10337 RVA: 0x001918CA File Offset: 0x0018FACA
	public WildSpawnType EscortType { get; set; }

	// Token: 0x170006E4 RID: 1764
	// (get) Token: 0x06002862 RID: 10338 RVA: 0x001918D3 File Offset: 0x0018FAD3
	// (set) Token: 0x06002863 RID: 10339 RVA: 0x001918DB File Offset: 0x0018FADB
	public int EscortCount { get; set; }

	// Token: 0x170006E5 RID: 1765
	// (get) Token: 0x06002864 RID: 10340 RVA: 0x001918E4 File Offset: 0x0018FAE4
	// (set) Token: 0x06002865 RID: 10341 RVA: 0x001918EC File Offset: 0x0018FAEC
	public string BornZone { get; set; }

	// Token: 0x170006E6 RID: 1766
	// (get) Token: 0x06002866 RID: 10342 RVA: 0x001918F5 File Offset: 0x0018FAF5
	// (set) Token: 0x06002867 RID: 10343 RVA: 0x001918FD File Offset: 0x0018FAFD
	public bool ShallSpawn { get; set; }

	// Token: 0x170006E7 RID: 1767
	// (get) Token: 0x06002868 RID: 10344 RVA: 0x00191906 File Offset: 0x0018FB06
	// (set) Token: 0x06002869 RID: 10345 RVA: 0x0019190E File Offset: 0x0018FB0E
	public BotDifficulty BossDif { get; set; } = BotDifficulty.normal;

	// Token: 0x170006E8 RID: 1768
	// (get) Token: 0x0600286A RID: 10346 RVA: 0x00191917 File Offset: 0x0018FB17
	// (set) Token: 0x0600286B RID: 10347 RVA: 0x0019191F File Offset: 0x0018FB1F
	public BotDifficulty EscortDif { get; set; } = BotDifficulty.normal;

	// Token: 0x170006E9 RID: 1769
	// (get) Token: 0x0600286C RID: 10348 RVA: 0x00191928 File Offset: 0x0018FB28
	// (set) Token: 0x0600286D RID: 10349 RVA: 0x00191930 File Offset: 0x0018FB30
	public SpawnTriggerType TriggerType { get; set; }

	// Token: 0x170006EA RID: 1770
	// (get) Token: 0x0600286E RID: 10350 RVA: 0x00191939 File Offset: 0x0018FB39
	// (set) Token: 0x0600286F RID: 10351 RVA: 0x00191941 File Offset: 0x0018FB41
	public bool Activated { get; set; }

	// Token: 0x06002870 RID: 10352 RVA: 0x0019194A File Offset: 0x0018FB4A
	public bool IsStartWave()
	{
		return this.Time < 0f && this.TriggerType == SpawnTriggerType.none;
	}

	// Token: 0x06002871 RID: 10353 RVA: 0x00191964 File Offset: 0x0018FB64
	public void ParseMainTypesTypes()
	{
		this.CalculateChance();
		this.Activated = false;
		this.method_4();
		this.method_3();
		this.method_2();
		this.method_1();
		this.method_0();
	}

	// Token: 0x06002872 RID: 10354 RVA: 0x00191991 File Offset: 0x0018FB91
	public void CalculateChance()
	{
		this.ShallSpawn = GClass856.IsTrue100(this.BossChance);
	}

	// Token: 0x06002873 RID: 10355 RVA: 0x001919A4 File Offset: 0x0018FBA4
	public void method_0()
	{
		this.EscortDif = (BotDifficulty)Enum.Parse(typeof(BotDifficulty), this.BossEscortDifficult);
	}

	// Token: 0x06002874 RID: 10356 RVA: 0x001919C6 File Offset: 0x0018FBC6
	public void method_1()
	{
		this.BossDif = (BotDifficulty)Enum.Parse(typeof(BotDifficulty), this.BossDifficult);
	}

	// Token: 0x06002875 RID: 10357 RVA: 0x001919E8 File Offset: 0x0018FBE8
	public void method_2()
	{
		this.EscortType = (WildSpawnType)Enum.Parse(typeof(WildSpawnType), this.BossEscortType);
	}

	// Token: 0x06002876 RID: 10358 RVA: 0x00191A0A File Offset: 0x0018FC0A
	public void method_3()
	{
		this.BossType = (WildSpawnType)Enum.Parse(typeof(WildSpawnType), this.BossName);
	}

	// Token: 0x06002877 RID: 10359 RVA: 0x00191A2C File Offset: 0x0018FC2C
	public void method_4()
	{
		if (!string.IsNullOrEmpty(this.TriggerName))
		{
			this.TriggerType = (SpawnTriggerType)Enum.Parse(typeof(SpawnTriggerType), this.TriggerName);
		}
	}

	// Token: 0x06002878 RID: 10360 RVA: 0x00314368 File Offset: 0x00312568
	public void Init()
	{
		this.ShallSpawn = GClass856.IsTrue100(this.BossChance);
		this.Activated = false;
		this.ParseMainTypesTypes();
		string[] array = this.BossEscortAmount.Split(',', StringSplitOptions.None);
		List<int> list = new List<int>();
		try
		{
			foreach (string s in array)
			{
				list.Add(int.Parse(s));
			}
		}
		catch (Exception)
		{
			list.Add(0);
		}
		int num = list.RandomElement<int>();
		this.BornZone = this.BossZone.Split(',', StringSplitOptions.None).RandomElement<string>();
		if (this.Supports != null && this.Supports.Length != 0)
		{
			this.SubDatas = new List<BossLocationSpawnSubData>();
			foreach (WildSpawnSupports wildSpawnSupports in this.Supports)
			{
				BotDifficulty difficulty = (BotDifficulty)Enum.Parse(typeof(BotDifficulty), wildSpawnSupports.BossEscortDifficult.RandomElement<string>());
				this.SubDatas.Add(new BossLocationSpawnSubData(wildSpawnSupports.BossEscortAmount, wildSpawnSupports.BossEscortType, difficulty));
			}
		}
		if (this.SubDatas != null)
		{
			foreach (BossLocationSpawnSubData bossLocationSpawnSubData in this.SubDatas)
			{
				num += bossLocationSpawnSubData.BossEscortAmount;
			}
		}
		this.EscortCount = num;
	}

	// Token: 0x06002879 RID: 10361 RVA: 0x00191A5B File Offset: 0x0018FC5B
	public List<BossLocationSpawnSubData> GetEscors()
	{
		return this.SubDatas;
	}

	// Token: 0x0600287A RID: 10362 RVA: 0x003144E4 File Offset: 0x003126E4
	public BossLocationSpawn Copy()
	{
		BossLocationSpawn bossLocationSpawn = new BossLocationSpawn
		{
			BossName = this.BossName,
			BossChance = this.BossChance,
			BossZone = this.BossZone,
			BossPlayer = this.BossPlayer,
			BossDifficult = this.BossDifficult,
			BossEscortDifficult = this.BossEscortDifficult,
			BossEscortType = this.BossEscortType,
			BossEscortAmount = this.BossEscortAmount,
			TriggerName = this.TriggerName,
			TriggerId = this.TriggerId,
			Time = this.Time,
			Delay = this.Delay,
			IgnoreMaxBots = this.IgnoreMaxBots,
			ForceSpawn = this.ForceSpawn,
			DependKarma = this.DependKarma
		};
		if (this.Supports != null && this.Supports.Length != 0)
		{
			WildSpawnSupports[] array = new WildSpawnSupports[this.Supports.Length];
			for (int i = 0; i < this.Supports.Length; i++)
			{
				WildSpawnSupports wildSpawnSupports = this.Supports[i];
				array[i] = wildSpawnSupports.Copy();
			}
			bossLocationSpawn.Supports = array;
		}
		return bossLocationSpawn;
	}

	// Token: 0x0600287B RID: 10363 RVA: 0x003145F8 File Offset: 0x003127F8
	public List<WaveInfoClass> GetUsingTypes()
	{
		List<WaveInfoClass> list = new List<WaveInfoClass>();
		list.Add(new WaveInfoClass(1, this.BossType, this.BossDif));
		if (this.SubDatas != null)
		{
			using (List<BossLocationSpawnSubData>.Enumerator enumerator = this.SubDatas.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					BossLocationSpawnSubData bossLocationSpawnSubData = enumerator.Current;
					list.Add(bossLocationSpawnSubData.GetTypesBotWave());
				}
				return list;
			}
		}
		int num = this.EscortCount;
		if (this.EscortType == WildSpawnType.followerZryachiy)
		{
			num += 3;
		}
		list.Add(new WaveInfoClass(num, this.EscortType, this.EscortDif));
		return list;
	}

	// Token: 0x0600287C RID: 10364 RVA: 0x003146A8 File Offset: 0x003128A8
	public string DebugInfo()
	{
		return string.Format("BOSS_WAVE info: BossName: {0}, BossChance: {1}, BossZone: {2}, BossPlayer: {3}, BossDifficult: {4}, BossEscortDifficult: {5}, BossEscortType: {6}, BossEscortAmount: {7} DependKarma:{8} TriggerId:{9} TriggerName:{10}", new object[]
		{
			this.BossName,
			this.BossChance,
			this.BossZone,
			this.BossPlayer,
			this.BossDifficult,
			this.BossEscortDifficult,
			this.BossEscortType,
			this.BossEscortAmount,
			this.DependKarma,
			this.TriggerId,
			this.TriggerName
		});
	}

	// Token: 0x0600287D RID: 10365 RVA: 0x0031473C File Offset: 0x0031293C
	public List<BotZone> GetPossibleZones(BotZone[] allZones, List<BotZone> markedBossZone, Vector3 closestsPos)
	{
		BossLocationSpawn.Class287 @class = new BossLocationSpawn.Class287();
		@class.closestsPos = closestsPos;
		if (this.PossibleShuffledZones.Count > 0)
		{
			return this.PossibleShuffledZones;
		}
		if (this.BornZone != null && this.BornZone.Length > 1)
		{
			this.method_5(allZones, markedBossZone);
		}
		else
		{
			markedBossZone.Sort(new Comparison<BotZone>(@class.method_0));
			this.PossibleShuffledZones = markedBossZone.ToList<BotZone>();
			StringBuilder stringBuilder = new StringBuilder("sorted");
			foreach (BotZone botZone in this.PossibleShuffledZones)
			{
				stringBuilder.Append("    zone:" + botZone.name);
			}
		}
		return this.PossibleShuffledZones;
	}

	// Token: 0x0600287E RID: 10366 RVA: 0x00314814 File Offset: 0x00312A14
	public List<BotZone> GetPossibleZones(BotZone[] allZones, List<BotZone> markedBossZone)
	{
		if (this.PossibleShuffledZones.Count > 0)
		{
			return this.PossibleShuffledZones;
		}
		this.PossibleShuffledZones.Clear();
		if (this.BornZone != null && this.BornZone.Length > 1)
		{
			this.method_5(allZones, markedBossZone);
		}
		else
		{
			this.PossibleShuffledZones = markedBossZone.Shuffle<BotZone>();
		}
		return this.PossibleShuffledZones;
	}

	// Token: 0x0600287F RID: 10367 RVA: 0x00314874 File Offset: 0x00312A74
	public void method_5(BotZone[] allZones, List<BotZone> markedBossZone)
	{
		string bornZone = this.BornZone;
		BotZone botZone = null;
		foreach (BotZone botZone2 in allZones)
		{
			if (botZone2.NameZone.Equals(bornZone))
			{
				botZone = botZone2;
			}
		}
		if (botZone == null)
		{
			this.PossibleShuffledZones = new List<BotZone>
			{
				markedBossZone.RandomElement<BotZone>()
			};
			return;
		}
		this.PossibleShuffledZones = new List<BotZone>
		{
			botZone
		};
	}

	// Token: 0x06002880 RID: 10368 RVA: 0x003148E0 File Offset: 0x00312AE0
	public bool ShouldSpawnByKarma()
	{
		if (!this.DependKarma)
		{
			return this.ShallSpawn;
		}
		List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
		float num = float.MaxValue;
		int num2 = 0;
		foreach (Player player in allAlivePlayersList)
		{
			if (!player.IsAI)
			{
				num2++;
				float num3 = player.Profile.KarmaValue;
				if (num3 < num)
				{
					num = num3;
				}
			}
		}
		if (num < 0.5f)
		{
			float v = this.BossChance / Mathf.Pow(1000f, num);
			this.ShallSpawn = GClass856.IsTrue100(v);
			return this.ShallSpawn;
		}
		this.ShallSpawn = false;
		return this.ShallSpawn;
	}

	// Token: 0x04001C01 RID: 7169
	public string BossName = "";

	// Token: 0x04001C02 RID: 7170
	public float BossChance = -1f;

	// Token: 0x04001C03 RID: 7171
	public string BossZone = "";

	// Token: 0x04001C04 RID: 7172
	public bool BossPlayer;

	// Token: 0x04001C05 RID: 7173
	public string BossDifficult;

	// Token: 0x04001C06 RID: 7174
	public string BossEscortDifficult;

	// Token: 0x04001C07 RID: 7175
	public string BossEscortType = "";

	// Token: 0x04001C08 RID: 7176
	public string BossEscortAmount = "";

	// Token: 0x04001C09 RID: 7177
	public float Time;

	// Token: 0x04001C0A RID: 7178
	public float Delay;

	// Token: 0x04001C0B RID: 7179
	public string TriggerId = "";

	// Token: 0x04001C0C RID: 7180
	public string TriggerName = "";

	// Token: 0x04001C0D RID: 7181
	public bool IgnoreMaxBots;

	// Token: 0x04001C0E RID: 7182
	public bool ForceSpawn;

	// Token: 0x04001C0F RID: 7183
	public bool DependKarma;

	// Token: 0x04001C10 RID: 7184
	public Vector3? PerfectPos;

	// Token: 0x04001C11 RID: 7185
	public WildSpawnSupports[] Supports;

	// Token: 0x04001C12 RID: 7186
	public bool ShowOnTarkovMap;

	// Token: 0x04001C13 RID: 7187
	public bool ShowOnTarkovMapPvE;

	// Token: 0x04001C14 RID: 7188
	[NonSerialized]
	public List<BossLocationSpawnSubData> SubDatas;

	// Token: 0x04001C15 RID: 7189
	[NonSerialized]
	public const float MIN_KARMA_TO_RECALC = 0.5f;

	// Token: 0x04001C16 RID: 7190
	[NonSerialized]
	public List<BotZone> PossibleShuffledZones = new List<BotZone>();

	// Token: 0x020022E6 RID: 8934
	[CompilerGenerated]
	public class Class287
	{
		// Token: 0x06010F5D RID: 69469 RVA: 0x00646D04 File Offset: 0x00644F04
		public int method_0(BotZone x, BotZone y)
		{
			float sqrMagnitude = (x.CenterOfSpawnPoints - this.closestsPos).sqrMagnitude;
			float sqrMagnitude2 = (y.CenterOfSpawnPoints - this.closestsPos).sqrMagnitude;
			if (sqrMagnitude < sqrMagnitude2)
			{
				return -1;
			}
			if (sqrMagnitude > sqrMagnitude2)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0400D1FA RID: 53754
		public Vector3 closestsPos;
	}
}
