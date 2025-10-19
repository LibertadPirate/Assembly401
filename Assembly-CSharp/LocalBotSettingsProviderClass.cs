using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using EFT;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020004B4 RID: 1204
public abstract class LocalBotSettingsProviderClass
{
	// Token: 0x060028B0 RID: 10416 RVA: 0x00191D2E File Offset: 0x0018FF2E
	public static string smethod_0(bool isPve)
	{
		if (!isPve)
		{
			return LocalBotSettingsProviderClass.String_3;
		}
		return LocalBotSettingsProviderClass.String_4;
	}

	// Token: 0x060028B1 RID: 10417 RVA: 0x00191D3E File Offset: 0x0018FF3E
	public static string smethod_1(bool isPve)
	{
		if (!isPve)
		{
			return LocalBotSettingsProviderClass.String_5;
		}
		return LocalBotSettingsProviderClass.String_6;
	}

	// Token: 0x060028B2 RID: 10418 RVA: 0x00191D4E File Offset: 0x0018FF4E
	public static GClass624<BotDifficulty, WildSpawnType, BotSettingsComponents> smethod_2(bool isPve)
	{
		if (!isPve)
		{
			return LocalBotSettingsProviderClass.Gclass624_0;
		}
		return LocalBotSettingsProviderClass.Gclass624_1;
	}

	// Token: 0x060028B3 RID: 10419 RVA: 0x003159A8 File Offset: 0x00313BA8
	public static BotDifficulty CheckOnExclude(BotDifficulty d, WildSpawnType wst)
	{
		List<BotDifficulty> list;
		if (LocalBotSettingsProviderClass.Dictionary_1.TryGetValue(wst, out list) && list.Contains(d))
		{
			return BotDifficulty.normal;
		}
		return d;
	}

	// Token: 0x060028B4 RID: 10420 RVA: 0x003159D0 File Offset: 0x00313BD0
	public static BotSettingsComponents GetSettings(BotDifficulty difficulty, WildSpawnType role, bool isPve)
	{
		if (!LocalBotSettingsProviderClass.Bool_0)
		{
			LocalBotSettingsProviderClass.Load();
		}
		BotSettingsComponents result;
		try
		{
			result = LocalBotSettingsProviderClass.smethod_2(isPve).Get(LocalBotSettingsProviderClass.CheckOnExclude(difficulty, role), role).Copy();
		}
		catch (Exception)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (GClass623<BotDifficulty, WildSpawnType, BotSettingsComponents> gclass in LocalBotSettingsProviderClass.smethod_2(isPve).GetAllVals())
			{
				stringBuilder.Append(" " + gclass.PrimaryKey.ToString() + "  " + gclass.SecondaryKey.ToString());
			}
			throw;
		}
		return result;
	}

	// Token: 0x060028B5 RID: 10421 RVA: 0x00315A94 File Offset: 0x00313C94
	public static void Save(GClass624<BotDifficulty, WildSpawnType, BotSettingsComponents> internalSettings)
	{
		foreach (GClass623<BotDifficulty, WildSpawnType, BotSettingsComponents> gclass in internalSettings.GetAllVals())
		{
			LocalBotSettingsProviderClass.smethod_4(gclass.PrimaryKey, gclass.SecondaryKey, gclass.Value, null);
		}
	}

	// Token: 0x060028B6 RID: 10422 RVA: 0x00191D5E File Offset: 0x0018FF5E
	public static void Save(BotDifficulty difficulty, WildSpawnType botRole, BotSettingsComponents internalSettings, Func<string, BotDifficulty, string> jsonPostprocessor = null)
	{
		LocalBotSettingsProviderClass.smethod_4(difficulty, botRole, internalSettings, jsonPostprocessor);
	}

	// Token: 0x060028B7 RID: 10423 RVA: 0x00315AF4 File Offset: 0x00313CF4
	public static string LoadCoreByString()
	{
		TextAsset textAsset = GClass861.Load<TextAsset>(string.Format(LocalBotSettingsProviderClass.String_5, "", ""));
		if (textAsset == null)
		{
			return null;
		}
		return textAsset.text;
	}

	// Token: 0x060028B8 RID: 10424 RVA: 0x00315B2C File Offset: 0x00313D2C
	[CanBeNull]
	public static string LoadDifficultyStringInternal(BotDifficulty botDifficulty, WildSpawnType role, bool isPve)
	{
		TextAsset textAsset = GClass861.Load<TextAsset>(string.Format(LocalBotSettingsProviderClass.smethod_1(isPve), botDifficulty.ToString(), role.ToString()));
		if (textAsset == null)
		{
			return null;
		}
		return textAsset.text;
	}

	// Token: 0x060028B9 RID: 10425 RVA: 0x00315B78 File Offset: 0x00313D78
	public static void SaveDifficultyStringInternal(BotDifficulty botDifficulty, WildSpawnType role, bool isPve, string data)
	{
		string str = string.Format(LocalBotSettingsProviderClass.smethod_1(isPve), botDifficulty.ToString(), role.ToString());
		string path = Application.dataPath + "/CommonAssets/Scripts/AI/Resources/" + str + ".json";
		string directoryName = Path.GetDirectoryName(path);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		File.WriteAllText(path, data);
	}

	// Token: 0x060028BA RID: 10426 RVA: 0x00191D69 File Offset: 0x0018FF69
	public static string LoadInternalCoreByString()
	{
		if (File.Exists(LocalBotSettingsProviderClass.String_3))
		{
			return File.ReadAllText(LocalBotSettingsProviderClass.String_3);
		}
		return null;
	}

	// Token: 0x060028BB RID: 10427 RVA: 0x00315BEC File Offset: 0x00313DEC
	public static bool LoadInternal(out CoreBotSettingsClass core)
	{
		string text = LocalBotSettingsProviderClass.LoadCoreByString();
		if (text == null)
		{
			core = null;
			return false;
		}
		core = CoreBotSettingsClass.Create(text);
		if (GClass861.Load<TextAsset>(string.Format(LocalBotSettingsProviderClass.String_5, "", "")) != null)
		{
			foreach (object obj in Enum.GetValues(typeof(WildSpawnType)))
			{
				WildSpawnType wildSpawnType = (WildSpawnType)obj;
				foreach (object obj2 in Enum.GetValues(typeof(BotDifficulty)))
				{
					BotDifficulty botDifficulty = (BotDifficulty)obj2;
					BotDifficulty d = LocalBotSettingsProviderClass.CheckOnExclude(botDifficulty, wildSpawnType);
					BotSettingsComponents botSettingsComponents = LocalBotSettingsProviderClass.LoadByDifficulty(d, wildSpawnType, false, false);
					if (botSettingsComponents == null)
					{
						return false;
					}
					if (!LocalBotSettingsProviderClass.Gclass624_0.ContainsKey(botDifficulty, wildSpawnType))
					{
						LocalBotSettingsProviderClass.Gclass624_0.Add(botDifficulty, wildSpawnType, botSettingsComponents);
					}
					BotSettingsComponents botSettingsComponents2 = LocalBotSettingsProviderClass.LoadByDifficulty(d, wildSpawnType, false, true);
					if (botSettingsComponents2 != null)
					{
						if (!LocalBotSettingsProviderClass.Gclass624_1.ContainsKey(botDifficulty, wildSpawnType))
						{
							LocalBotSettingsProviderClass.Gclass624_1.Add(botDifficulty, wildSpawnType, botSettingsComponents2);
						}
					}
					else if (!LocalBotSettingsProviderClass.Gclass624_1.ContainsKey(botDifficulty, wildSpawnType))
					{
						LocalBotSettingsProviderClass.Gclass624_1.Add(botDifficulty, wildSpawnType, botSettingsComponents);
					}
				}
			}
			Debug.Log("Internal bot settings load");
			return true;
		}
		return false;
	}

	// Token: 0x060028BC RID: 10428 RVA: 0x00315D7C File Offset: 0x00313F7C
	public static bool LoadExternal()
	{
		bool result;
		try
		{
			string path = string.Format(LocalBotSettingsProviderClass.String_3, "", "");
			if (!File.Exists(path))
			{
				result = false;
			}
			else
			{
				LocalBotSettingsProviderClass.Core = CoreBotSettingsClass.Create(File.ReadAllText(path));
				foreach (object obj in Enum.GetValues(typeof(BotDifficulty)))
				{
					BotDifficulty botDifficulty = (BotDifficulty)obj;
					foreach (WildSpawnType wildSpawnType in LocalBotSettingsProviderClass.WildSpawnType_0)
					{
						BotDifficulty d = LocalBotSettingsProviderClass.CheckOnExclude(botDifficulty, wildSpawnType);
						BotSettingsComponents botSettingsComponents = LocalBotSettingsProviderClass.LoadByDifficulty(d, wildSpawnType, true, false);
						if (botSettingsComponents == null)
						{
							return false;
						}
						if (!LocalBotSettingsProviderClass.Gclass624_0.ContainsKey(botDifficulty, wildSpawnType))
						{
							LocalBotSettingsProviderClass.Gclass624_0.Add(botDifficulty, wildSpawnType, botSettingsComponents);
						}
						BotSettingsComponents botSettingsComponents2 = LocalBotSettingsProviderClass.LoadByDifficulty(d, wildSpawnType, true, true);
						if (botSettingsComponents2 != null)
						{
							if (!LocalBotSettingsProviderClass.Gclass624_1.ContainsKey(botDifficulty, wildSpawnType))
							{
								LocalBotSettingsProviderClass.Gclass624_1.Add(botDifficulty, wildSpawnType, botSettingsComponents2);
							}
						}
						else if (!LocalBotSettingsProviderClass.Gclass624_1.ContainsKey(botDifficulty, wildSpawnType))
						{
							LocalBotSettingsProviderClass.Gclass624_1.Add(botDifficulty, wildSpawnType, botSettingsComponents);
						}
					}
				}
				result = true;
			}
		}
		catch (Exception ex)
		{
			string str = "Can't load external settings. ex:";
			Exception ex2 = ex;
			Debug.LogError(str + ((ex2 != null) ? ex2.ToString() : null));
			result = false;
		}
		return result;
	}

	// Token: 0x060028BD RID: 10429 RVA: 0x00315F18 File Offset: 0x00314118
	public static void Load()
	{
		if (!LocalBotSettingsProviderClass.Bool_0)
		{
			bool flag = false;
			bool flag2 = false;
			try
			{
				if (flag = LocalBotSettingsProviderClass.LoadExternal())
				{
					Debug.Log("External bot settings load");
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("can't load external bots global settings ex:" + ex.StackTrace);
			}
			if (!flag)
			{
				flag2 = LocalBotSettingsProviderClass.LoadInternal(out LocalBotSettingsProviderClass.Core);
			}
			if (!flag2 && !flag)
			{
				Debug.Log("Code bot settings load");
			}
			LocalBotSettingsProviderClass.Bool_0 = true;
		}
	}

	// Token: 0x060028BE RID: 10430 RVA: 0x00315F94 File Offset: 0x00314194
	public static void Save(bool codeSettings, bool isPve)
	{
		string path = string.Format(LocalBotSettingsProviderClass.String_2, "", "");
		CoreBotSettingsClass obj;
		LocalBotSettingsProviderClass.LoadInternal(out obj);
		if (codeSettings)
		{
			LocalBotSettingsProviderClass.smethod_6(path, LocalBotSettingsProviderClass.Core.ToPrettyJson(Array.Empty<JsonConverter>()));
		}
		else
		{
			LocalBotSettingsProviderClass.smethod_6(path, obj.ToPrettyJson(Array.Empty<JsonConverter>()));
		}
		foreach (object obj2 in Enum.GetValues(typeof(BotDifficulty)))
		{
			BotDifficulty botDifficulty = (BotDifficulty)obj2;
			foreach (WildSpawnType role in LocalBotSettingsProviderClass.WildSpawnType_0)
			{
				LocalBotSettingsProviderClass.smethod_5(botDifficulty, role, codeSettings, isPve);
			}
		}
	}

	// Token: 0x060028BF RID: 10431 RVA: 0x00316068 File Offset: 0x00314268
	public static WildSpawnType smethod_3(WildSpawnType role)
	{
		WildSpawnType result;
		if (!LocalBotSettingsProviderClass.Dictionary_0.TryGetValue(role, out result))
		{
			result = role;
		}
		return result;
	}

	// Token: 0x060028C0 RID: 10432 RVA: 0x00316088 File Offset: 0x00314288
	public static BotSettingsComponents LoadByDifficulty(BotDifficulty d, WildSpawnType role, bool external, bool isPve)
	{
		BotSettingsComponents result;
		try
		{
			string pve = null;
			WildSpawnType role2 = LocalBotSettingsProviderClass.smethod_3(role);
			string pvp;
			if (external)
			{
				string path = string.Format(LocalBotSettingsProviderClass.smethod_0(false), d.ToString(), role2.ToString());
				if (isPve)
				{
					string path2 = string.Format(LocalBotSettingsProviderClass.smethod_0(true), d.ToString(), role2.ToString());
					if (File.Exists(path2))
					{
						pve = File.ReadAllText(path2);
					}
				}
				if (!File.Exists(path))
				{
					return null;
				}
				pvp = File.ReadAllText(path);
			}
			else
			{
				string text = LocalBotSettingsProviderClass.LoadDifficultyStringInternal(d, role2, false);
				if (text == null)
				{
					return null;
				}
				if (isPve)
				{
					string text2 = LocalBotSettingsProviderClass.LoadDifficultyStringInternal(d, role2, true);
					if (text2 != null)
					{
						pve = text2;
					}
				}
				pvp = text;
			}
			result = BotSettingsComponents.Create(pvp, pve, d, role);
		}
		catch (Exception ex)
		{
			Debug.LogError("Load AI settings error: BotDifficulty" + d.ToString() + "  role:" + role.ToString());
			throw ex;
		}
		return result;
	}

	// Token: 0x060028C1 RID: 10433 RVA: 0x00316190 File Offset: 0x00314390
	public static void smethod_4(BotDifficulty botDifficulty, WildSpawnType role, BotSettingsComponents settings, Func<string, BotDifficulty, string> jsonPostprocessor = null)
	{
		if (LocalBotSettingsProviderClass.CheckOnExclude(botDifficulty, role) == botDifficulty)
		{
			string path = string.Format(LocalBotSettingsProviderClass.String_2, botDifficulty.ToString(), role.ToString());
			string text = settings.ToPrettyJson(Array.Empty<JsonConverter>());
			if (jsonPostprocessor != null)
			{
				text = jsonPostprocessor(text, botDifficulty);
			}
			LocalBotSettingsProviderClass.smethod_6(path, text);
		}
	}

	// Token: 0x060028C2 RID: 10434 RVA: 0x003161EC File Offset: 0x003143EC
	public static void smethod_5(BotDifficulty botDifficulty, WildSpawnType role, bool dropSettings, bool isPve)
	{
		botDifficulty = LocalBotSettingsProviderClass.CheckOnExclude(botDifficulty, role);
		role = LocalBotSettingsProviderClass.smethod_3(role);
		BotSettingsComponents botSettingsComponents;
		if (LocalBotSettingsProviderClass.smethod_2(isPve).ContainsKey(botDifficulty, role))
		{
			botSettingsComponents = LocalBotSettingsProviderClass.smethod_2(isPve).Get(LocalBotSettingsProviderClass.CheckOnExclude(botDifficulty, role), role);
		}
		else
		{
			botSettingsComponents = new BotSettingsComponents();
		}
		if (dropSettings)
		{
			botSettingsComponents.Lay = new BotGlobalLayData();
			botSettingsComponents.Aiming = new BotGlobalAimingSettings();
			botSettingsComponents.Look = new BotGlobalLookData();
			botSettingsComponents.Shoot = new BotGlobalShootData();
			botSettingsComponents.Move = new BotGlobalsMoveSettings();
			botSettingsComponents.Grenade = new BotGlobalsGrenadeSettings();
			botSettingsComponents.Change = new BotGlobalsChangeSettings();
			botSettingsComponents.Cover = new BotGlobalsCoverSettings();
			botSettingsComponents.Patrol = new BotGlobalPatrolSettings();
			botSettingsComponents.Hearing = new BotGlobasHearingSettings();
			botSettingsComponents.Mind = new BotGlobalsMindSettings();
			botSettingsComponents.Boss = new BotGlobalsBossSettings();
			botSettingsComponents.Core = new BotGlobalsCoreSettingsClass();
			botSettingsComponents.Scattering = new BotGlobalsScatteringSettings();
		}
		LocalBotSettingsProviderClass.smethod_4(botDifficulty, role, botSettingsComponents, null);
	}

	// Token: 0x060028C3 RID: 10435 RVA: 0x003162E4 File Offset: 0x003144E4
	public static void smethod_6(string path, string data)
	{
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		File.Create(path).Dispose();
		StreamWriter streamWriter = new StreamWriter(path);
		streamWriter.Write(data);
		streamWriter.Flush();
		streamWriter.Close();
	}

	// Token: 0x17000703 RID: 1795
	// (get) Token: 0x060028C4 RID: 10436 RVA: 0x00191D83 File Offset: 0x0018FF83
	public static WildSpawnType[] WildSpawnType_0
	{
		get
		{
			return (WildSpawnType[])Enum.GetValues(typeof(WildSpawnType));
		}
	}

	// Token: 0x04001D01 RID: 7425
	[NonSerialized]
	public const string String_0 = "Settings/{0}_{1}_BotGlobalSettings";

	// Token: 0x04001D02 RID: 7426
	[NonSerialized]
	public const string String_1 = "Settings/PvE/{0}_{1}_PvE_BotGlobalSettings";

	// Token: 0x04001D03 RID: 7427
	[NonSerialized]
	public static string String_2 = "Assets/CommonAssets/Scripts/AI/Resources/Settings/{0}_{1}_BotGlobalSettings.json";

	// Token: 0x04001D04 RID: 7428
	[NonSerialized]
	public static string String_3 = "Settings/{0}_{1}_BotGlobalSettings.json";

	// Token: 0x04001D05 RID: 7429
	[NonSerialized]
	public static string String_4 = "Settings/PvE/{0}_{1}_PvE_BotGlobalSettings.json";

	// Token: 0x04001D06 RID: 7430
	[NonSerialized]
	public static string String_5 = "Settings/{0}_{1}_BotGlobalSettings";

	// Token: 0x04001D07 RID: 7431
	[NonSerialized]
	public static string String_6 = "Settings/PvE/{0}_{1}_PvE_BotGlobalSettings";

	// Token: 0x04001D08 RID: 7432
	[NonSerialized]
	public static GClass624<BotDifficulty, WildSpawnType, BotSettingsComponents> Gclass624_0 = new GClass624<BotDifficulty, WildSpawnType, BotSettingsComponents>();

	// Token: 0x04001D09 RID: 7433
	[NonSerialized]
	public static GClass624<BotDifficulty, WildSpawnType, BotSettingsComponents> Gclass624_1 = new GClass624<BotDifficulty, WildSpawnType, BotSettingsComponents>();

	// Token: 0x04001D0A RID: 7434
	public static CoreBotSettingsClass Core = new CoreBotSettingsClass();

	// Token: 0x04001D0B RID: 7435
	[NonSerialized]
	public static Dictionary<WildSpawnType, WildSpawnType> Dictionary_0 = new Dictionary<WildSpawnType, WildSpawnType>
	{
		{
			WildSpawnType.assaultGroup,
			WildSpawnType.assault
		}
	};

	// Token: 0x04001D0C RID: 7436
	[NonSerialized]
	public static Dictionary<WildSpawnType, List<BotDifficulty>> Dictionary_1 = new Dictionary<WildSpawnType, List<BotDifficulty>>
	{
		{
			WildSpawnType.infectedAssault,
			new List<BotDifficulty>
			{
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.infectedPmc,
			new List<BotDifficulty>
			{
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.infectedCivil,
			new List<BotDifficulty>
			{
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.assaultGroup,
			new List<BotDifficulty>
			{
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.infectedLaborant,
			new List<BotDifficulty>
			{
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.pmcBEAR,
			new List<BotDifficulty>
			{
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.pmcUSEC,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.exUsec,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.sectactPriestEvent,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.peacefullZryachiyEvent,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.ravangeZryachiyEvent,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.arenaFighterEvent,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.skier,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.peacemaker,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.pmcBot,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.crazyAssaultEvent,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.arenaFighter,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerTest,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossTest,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossKilla,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossBully,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerBully,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossKojaniy,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossZryachiy,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerZryachiy,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerKojaniy,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossGluhar,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerKolontaySecurity,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerKolontayAssault,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerGluharAssault,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerGluharScout,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerGluharSecurity,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerGluharSnipe,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.test,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.spiritWinter,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.spiritSpring,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossSanitar,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerSanitar,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.sectantPrizrak,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.sectantPredvestnik,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.sectantOni,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.sectantPriest,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.sectantWarrior,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossTagilla,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.infectedTagilla,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossTagillaAgro,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.tagillaHelperAgro,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossKillaAgro,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerTagilla,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.gifter,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossKnight,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossPartisan,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerBoar,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerBoarClose1,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerBoarClose2,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossBoar,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossKolontay,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.bossBoarSniper,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerBigPipe,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.followerBirdEye,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		},
		{
			WildSpawnType.shooterBTR,
			new List<BotDifficulty>
			{
				BotDifficulty.easy,
				BotDifficulty.hard,
				BotDifficulty.impossible
			}
		}
	};

	// Token: 0x04001D0D RID: 7437
	[NonSerialized]
	public static bool Bool_0;
}
