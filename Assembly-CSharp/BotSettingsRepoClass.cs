using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000654 RID: 1620
public abstract class BotSettingsRepoClass
{
	// Token: 0x17000914 RID: 2324
	// (get) Token: 0x0600369D RID: 13981 RVA: 0x0019B189 File Offset: 0x00199389
	public static string String_0
	{
		get
		{
			return EPlayerSide.Savage.ToStringNoBox<EPlayerSide>();
		}
	}

	// Token: 0x0600369E RID: 13982 RVA: 0x0019B191 File Offset: 0x00199391
	public static string GetScavRoleKey(this WildSpawnType role)
	{
		return BotSettingsRepoClass.Dictionary_0[role].ScavRoleKey;
	}

	// Token: 0x0600369F RID: 13983 RVA: 0x0019B1A3 File Offset: 0x001993A3
	public static bool IsHostileToEverybody(this WildSpawnType role)
	{
		return BotSettingsRepoClass.Dictionary_0[role].IsHostileToEverybody;
	}

	// Token: 0x060036A0 RID: 13984 RVA: 0x0019B1B5 File Offset: 0x001993B5
	public static bool IsMidPriorityBossOrFollower(this WildSpawnType role)
	{
		return role == WildSpawnType.pmcBot || role == WildSpawnType.exUsec || role == WildSpawnType.arenaFighter;
	}

	// Token: 0x060036A1 RID: 13985 RVA: 0x0019B1C8 File Offset: 0x001993C8
	public static bool ShallUseFastAnimator(this WildSpawnType role)
	{
		return role - WildSpawnType.bossTagilla > 1 && role - WildSpawnType.infectedTagilla > 1;
	}

	// Token: 0x060036A2 RID: 13986 RVA: 0x0034541C File Offset: 0x0034361C
	public static void Init()
	{
		if (BotSettingsRepoClass.Bool_0)
		{
			return;
		}
		foreach (WildSpawnType key in (WildSpawnType[])Enum.GetValues(typeof(WildSpawnType)))
		{
			if (!BotSettingsRepoClass.Dictionary_0.ContainsKey(key))
			{
				Debug.LogError("BLOCKER ERROR. Add settings for role:" + key.ToString());
			}
		}
		BotSettingsRepoClass.Dictionary_0[WildSpawnType.followerTagilla].CountAsBossForStatistics = new bool?(true);
		BotSettingsRepoClass.Dictionary_0[WildSpawnType.followerBigPipe].CountAsBossForStatistics = new bool?(true);
		BotSettingsRepoClass.Dictionary_0[WildSpawnType.followerBirdEye].CountAsBossForStatistics = new bool?(true);
		BotSettingsRepoClass.Dictionary_0[WildSpawnType.followerZryachiy].CountAsBossForStatistics = new bool?(true);
		BotSettingsRepoClass.Dictionary_0[WildSpawnType.bossZryachiy].CountAsBossForStatistics = new bool?(true);
		BotSettingsRepoClass.Dictionary_0[WildSpawnType.assaultGroup].CountAsBossForStatistics = new bool?(false);
		BotSettingsRepoClass.Bool_0 = true;
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_0);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_1);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_2);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_3);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_4);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_5);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_8);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_9);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_11);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_6);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_7);
		BotSettingsRepoClass.smethod_0(BotSettingsRepoClass.List_10);
	}

	// Token: 0x060036A3 RID: 13987 RVA: 0x0034558C File Offset: 0x0034378C
	public static bool CountAsBossForStatistics(this WildSpawnType role)
	{
		bool? countAsBossForStatistics = BotSettingsRepoClass.Dictionary_0[role].CountAsBossForStatistics;
		if (countAsBossForStatistics != null)
		{
			return countAsBossForStatistics.Value;
		}
		return role.IsBoss();
	}

	// Token: 0x060036A4 RID: 13988 RVA: 0x003455C4 File Offset: 0x003437C4
	public static bool IsSuitable(WildSpawnType test1, WildSpawnType test2)
	{
		HashSet<WildSpawnType> hashSet;
		return test1 == test2 || (BotSettingsRepoClass.Dictionary_1.TryGetValue(test1, out hashSet) && hashSet.Contains(test2));
	}

	// Token: 0x060036A5 RID: 13989 RVA: 0x003455F0 File Offset: 0x003437F0
	public static ETagStatus GetPhraseTagFromRole(WildSpawnType role)
	{
		GClass790 gclass;
		if (BotSettingsRepoClass.Dictionary_0.TryGetValue(role, out gclass))
		{
			return gclass.PhraseTag;
		}
		return (ETagStatus)0;
	}

	// Token: 0x060036A6 RID: 13990 RVA: 0x00345614 File Offset: 0x00343814
	public static void smethod_0(List<WildSpawnType> p0)
	{
		foreach (WildSpawnType wildSpawnType in p0)
		{
			HashSet<WildSpawnType> hashSet = new HashSet<WildSpawnType>();
			foreach (WildSpawnType wildSpawnType2 in p0)
			{
				if (wildSpawnType2 != wildSpawnType)
				{
					hashSet.Add(wildSpawnType2);
				}
			}
			BotSettingsRepoClass.Dictionary_1.Add(wildSpawnType, hashSet);
		}
	}

	// Token: 0x060036A7 RID: 13991 RVA: 0x003456B4 File Offset: 0x003438B4
	public static bool IsBoss(this WildSpawnType role)
	{
		GClass790 gclass;
		return BotSettingsRepoClass.Dictionary_0.TryGetValue(role, out gclass) && gclass.IsBoss;
	}

	// Token: 0x060036A8 RID: 13992 RVA: 0x003456D8 File Offset: 0x003438D8
	public static bool IsPureBoss(this WildSpawnType role)
	{
		GClass790 gclass;
		return BotSettingsRepoClass.Dictionary_0.TryGetValue(role, out gclass) && (gclass.IsBoss && !role.IsFollower()) && !role.IsSectant();
	}

	// Token: 0x060036A9 RID: 13993 RVA: 0x0019B1DB File Offset: 0x001993DB
	public static bool IsExUsec(this WildSpawnType role)
	{
		return role == WildSpawnType.exUsec || role == WildSpawnType.bossKnight || role == WildSpawnType.followerBigPipe || role == WildSpawnType.followerBirdEye;
	}

	// Token: 0x060036AA RID: 13994 RVA: 0x0019B1F3 File Offset: 0x001993F3
	public static bool IsSectant(this WildSpawnType role)
	{
		return role == WildSpawnType.sectantPriest || role == WildSpawnType.sectantWarrior || role == WildSpawnType.sectantOni || role == WildSpawnType.sectantPredvestnik || role == WildSpawnType.sectantPrizrak;
	}

	// Token: 0x060036AB RID: 13995 RVA: 0x0019B210 File Offset: 0x00199410
	public static bool IsPmcBot(this WildSpawnType role)
	{
		return role == WildSpawnType.pmcBEAR || role == WildSpawnType.pmcUSEC;
	}

	// Token: 0x060036AC RID: 13996 RVA: 0x0019B21E File Offset: 0x0019941E
	public static bool IsInfected(this WildSpawnType role)
	{
		return role == WildSpawnType.infectedCivil || role == WildSpawnType.infectedLaborant || role == WildSpawnType.infectedAssault || role == WildSpawnType.infectedPmc || role == WildSpawnType.infectedTagilla;
	}

	// Token: 0x060036AD RID: 13997 RVA: 0x0019B23B File Offset: 0x0019943B
	public static bool IsFollower(this WildSpawnType role)
	{
		return BotSettingsRepoClass.Dictionary_0[role].IsFollower;
	}

	// Token: 0x060036AE RID: 13998 RVA: 0x0019B24D File Offset: 0x0019944D
	public static bool IsBossOrFollower(this WildSpawnType role)
	{
		return role.IsBoss() || role.IsFollower();
	}

	// Token: 0x04002B37 RID: 11063
	[NonSerialized]
	public const string String_0_1 = "ScavRole/Boss";

	// Token: 0x04002B38 RID: 11064
	[NonSerialized]
	public const string String_1 = "ScavRole/Follower";

	// Token: 0x04002B39 RID: 11065
	[NonSerialized]
	public const string String_2 = "ScavRole/Sectant";

	// Token: 0x04002B3A RID: 11066
	[NonSerialized]
	public static bool Bool_0 = false;

	// Token: 0x04002B3B RID: 11067
	[NonSerialized]
	public static Dictionary<WildSpawnType, GClass790> Dictionary_0 = new Dictionary<WildSpawnType, GClass790>
	{
		{
			WildSpawnType.crazyAssaultEvent,
			new GClass790(false, false, false, BotSettingsRepoClass.String_0, (ETagStatus)0)
		},
		{
			WildSpawnType.assault,
			new GClass790(false, false, false, BotSettingsRepoClass.String_0, (ETagStatus)0)
		},
		{
			WildSpawnType.tagillaHelperAgro,
			new GClass790(false, false, false, BotSettingsRepoClass.String_0, (ETagStatus)0)
		},
		{
			WildSpawnType.skier,
			new GClass790(false, false, false, BotSettingsRepoClass.String_0, (ETagStatus)0)
		},
		{
			WildSpawnType.peacemaker,
			new GClass790(false, false, false, BotSettingsRepoClass.String_0, (ETagStatus)0)
		},
		{
			WildSpawnType.cursedAssault,
			new GClass790(false, false, false, BotSettingsRepoClass.String_0, (ETagStatus)0)
		},
		{
			WildSpawnType.test,
			new GClass790(false, false, false, BotSettingsRepoClass.String_0, (ETagStatus)0)
		},
		{
			WildSpawnType.spiritWinter,
			new GClass790(false, false, false, BotSettingsRepoClass.String_0, (ETagStatus)0)
		},
		{
			WildSpawnType.spiritSpring,
			new GClass790(false, false, false, BotSettingsRepoClass.String_0, (ETagStatus)0)
		},
		{
			WildSpawnType.marksman,
			new GClass790(false, false, false, "ScavRole/Marksman", (ETagStatus)0)
		},
		{
			WildSpawnType.assaultGroup,
			new GClass790(true, true, false, BotSettingsRepoClass.String_0, (ETagStatus)0)
		},
		{
			WildSpawnType.sectantPriest,
			new GClass790(true, false, true, "ScavRole/Sectant", (ETagStatus)0)
		},
		{
			WildSpawnType.sectantOni,
			new GClass790(true, false, true, "ScavRole/Sectant", (ETagStatus)0)
		},
		{
			WildSpawnType.sectantPrizrak,
			new GClass790(true, false, true, "ScavRole/Sectant", (ETagStatus)0)
		},
		{
			WildSpawnType.sectantPredvestnik,
			new GClass790(true, false, true, "ScavRole/Sectant", (ETagStatus)0)
		},
		{
			WildSpawnType.sectantWarrior,
			new GClass790(false, true, true, "ScavRole/Sectant", (ETagStatus)0)
		},
		{
			WildSpawnType.arenaFighterEvent,
			new GClass790(true, true, true, "ScavRole/ArenaFighterEvent", (ETagStatus)0)
		},
		{
			WildSpawnType.pmcUSEC,
			new GClass790(true, true, true, "ScavRole/PmcBot", (ETagStatus)0)
		},
		{
			WildSpawnType.pmcBEAR,
			new GClass790(true, true, true, "ScavRole/PmcBot", (ETagStatus)0)
		},
		{
			WildSpawnType.pmcBot,
			new GClass790(true, true, true, "ScavRole/PmcBot", (ETagStatus)0)
		},
		{
			WildSpawnType.arenaFighter,
			new GClass790(true, true, true, "ScavRole/ArenaFighter", (ETagStatus)0)
		},
		{
			WildSpawnType.exUsec,
			new GClass790(true, true, true, "ScavRole/ExUsec", (ETagStatus)0)
		},
		{
			WildSpawnType.shooterBTR,
			new GClass790(true, true, true, "ScavRole/ShooterBTR", (ETagStatus)0)
		},
		{
			WildSpawnType.infectedAssault,
			new GClass790(false, false, true, "ScavRole/infectedAssault", (ETagStatus)0)
		},
		{
			WildSpawnType.infectedCivil,
			new GClass790(false, false, true, "ScavRole/infectedCivil", (ETagStatus)0)
		},
		{
			WildSpawnType.infectedLaborant,
			new GClass790(false, false, true, "ScavRole/infectedLaborant", (ETagStatus)0)
		},
		{
			WildSpawnType.infectedPmc,
			new GClass790(false, false, true, "ScavRole/infectedPmc", (ETagStatus)0)
		},
		{
			WildSpawnType.bossBoarSniper,
			new GClass790(true, false, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.bossBoar,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossKolontay,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossBully,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossGluhar,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossKilla,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossPartisan,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossKnight,
			new GClass790(true, false, false, "ScavRole/Boss", ETagStatus.Knight)
		},
		{
			WildSpawnType.bossKojaniy,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossSanitar,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossTagilla,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossTagillaAgro,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossKillaAgro,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.infectedTagilla,
			new GClass790(true, false, false, "ScavRole/infectedTagilla", (ETagStatus)0)
		},
		{
			WildSpawnType.bossZryachiy,
			new GClass790(true, false, true, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.peacefullZryachiyEvent,
			new GClass790(true, true, true, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.ravangeZryachiyEvent,
			new GClass790(true, true, true, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.sectactPriestEvent,
			new GClass790(true, true, true, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.bossTest,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.gifter,
			new GClass790(true, false, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.followerBoarClose1,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerBoarClose2,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerBoar,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerZryachiy,
			new GClass790(true, true, true, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.followerBigPipe,
			new GClass790(true, true, false, "ScavRole/Boss", ETagStatus.BigPipe)
		},
		{
			WildSpawnType.followerBirdEye,
			new GClass790(true, true, false, "ScavRole/Boss", ETagStatus.Birdeye)
		},
		{
			WildSpawnType.followerBully,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerKolontaySecurity,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerKolontayAssault,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerGluharAssault,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerGluharScout,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerGluharSecurity,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerGluharSnipe,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerKojaniy,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerSanitar,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		},
		{
			WildSpawnType.followerTagilla,
			new GClass790(false, true, false, "ScavRole/Boss", (ETagStatus)0)
		},
		{
			WildSpawnType.followerTest,
			new GClass790(false, true, false, "ScavRole/Follower", (ETagStatus)0)
		}
	};

	// Token: 0x04002B3C RID: 11068
	[NonSerialized]
	public static Dictionary<WildSpawnType, HashSet<WildSpawnType>> Dictionary_1 = new Dictionary<WildSpawnType, HashSet<WildSpawnType>>();

	// Token: 0x04002B3D RID: 11069
	[NonSerialized]
	public static List<WildSpawnType> List_0 = new List<WildSpawnType>
	{
		WildSpawnType.bossKolontay,
		WildSpawnType.followerKolontayAssault,
		WildSpawnType.followerKolontaySecurity
	};

	// Token: 0x04002B3E RID: 11070
	[NonSerialized]
	public static List<WildSpawnType> List_1 = new List<WildSpawnType>
	{
		WildSpawnType.bossBoar,
		WildSpawnType.followerBoar,
		WildSpawnType.followerBoarClose1,
		WildSpawnType.followerBoarClose2
	};

	// Token: 0x04002B3F RID: 11071
	[NonSerialized]
	public static List<WildSpawnType> List_2 = new List<WildSpawnType>
	{
		WildSpawnType.bossGluhar,
		WildSpawnType.followerGluharAssault,
		WildSpawnType.followerGluharScout,
		WildSpawnType.followerGluharSecurity,
		WildSpawnType.followerGluharSnipe
	};

	// Token: 0x04002B40 RID: 11072
	[NonSerialized]
	public static List<WildSpawnType> List_3 = new List<WildSpawnType>
	{
		WildSpawnType.bossBully,
		WildSpawnType.followerBully
	};

	// Token: 0x04002B41 RID: 11073
	[NonSerialized]
	public static List<WildSpawnType> List_4 = new List<WildSpawnType>
	{
		WildSpawnType.bossZryachiy,
		WildSpawnType.followerZryachiy
	};

	// Token: 0x04002B42 RID: 11074
	[NonSerialized]
	public static List<WildSpawnType> List_5 = new List<WildSpawnType>
	{
		WildSpawnType.bossKojaniy,
		WildSpawnType.followerKojaniy
	};

	// Token: 0x04002B43 RID: 11075
	[NonSerialized]
	public static List<WildSpawnType> List_6 = new List<WildSpawnType>
	{
		WildSpawnType.bossKnight,
		WildSpawnType.followerBirdEye,
		WildSpawnType.followerBigPipe
	};

	// Token: 0x04002B44 RID: 11076
	[NonSerialized]
	public static List<WildSpawnType> List_7 = new List<WildSpawnType>
	{
		WildSpawnType.infectedCivil,
		WildSpawnType.infectedLaborant,
		WildSpawnType.infectedAssault
	};

	// Token: 0x04002B45 RID: 11077
	[NonSerialized]
	public static List<WildSpawnType> List_8 = new List<WildSpawnType>
	{
		WildSpawnType.bossSanitar,
		WildSpawnType.followerSanitar
	};

	// Token: 0x04002B46 RID: 11078
	[NonSerialized]
	public static List<WildSpawnType> List_9 = new List<WildSpawnType>
	{
		WildSpawnType.sectantWarrior,
		WildSpawnType.sectantPriest
	};

	// Token: 0x04002B47 RID: 11079
	[NonSerialized]
	public static List<WildSpawnType> List_10 = new List<WildSpawnType>
	{
		WildSpawnType.sectantPredvestnik,
		WildSpawnType.sectantOni,
		WildSpawnType.sectantPrizrak
	};

	// Token: 0x04002B48 RID: 11080
	[NonSerialized]
	public static List<WildSpawnType> List_11 = new List<WildSpawnType>
	{
		WildSpawnType.bossTest,
		WildSpawnType.followerTest
	};
}
