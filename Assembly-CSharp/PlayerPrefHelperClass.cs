using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001214 RID: 4628
public abstract class PlayerPrefHelperClass
{
	// Token: 0x17001609 RID: 5641
	// (get) Token: 0x06009122 RID: 37154 RVA: 0x001D92BC File Offset: 0x001D74BC
	public static string HideoutLightLevel
	{
		get
		{
			return PlayerPrefHelperClass.smethod_0("HideoutLightLevel");
		}
	}

	// Token: 0x1700160A RID: 5642
	// (get) Token: 0x06009123 RID: 37155 RVA: 0x001D92C8 File Offset: 0x001D74C8
	public static string HideoutWelcomeShown
	{
		get
		{
			return PlayerPrefHelperClass.smethod_0("hideout_welcome_shown");
		}
	}

	// Token: 0x06009124 RID: 37156 RVA: 0x004B0994 File Offset: 0x004AEB94
	public static void Init(string profileId)
	{
		PlayerPrefHelperClass.String_3 = profileId;
		if (PlayerPrefHelperClass.Bool_0)
		{
			foreach (string text in PlayerPrefHelperClass.List_0)
			{
				PlayerPrefs.DeleteKey(text);
				PlayerPrefs.DeleteKey(PlayerPrefHelperClass.smethod_0(text));
			}
			PlayerPrefHelperClass.Bool_0 = false;
			return;
		}
		if (!PlayerPrefs.HasKey(PlayerPrefHelperClass.HideoutLightLevel))
		{
			PlayerPrefHelperClass.SetInt(PlayerPrefHelperClass.HideoutLightLevel, PlayerPrefHelperClass.GetInt("HideoutLightLevel", 0));
		}
		if (!PlayerPrefs.HasKey(PlayerPrefHelperClass.HideoutWelcomeShown))
		{
			PlayerPrefHelperClass.SetBool(PlayerPrefHelperClass.HideoutWelcomeShown, PlayerPrefHelperClass.GetBool("hideout_welcome_shown", false));
		}
		try
		{
			PlayerPrefHelperClass.List_1 = JsonConvert.DeserializeObject<List<string>>(PlayerPrefHelperClass.GetString("favorite_scheme", "[]"));
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Prefs Deserialize Error: {0}", arg));
			PlayerPrefHelperClass.List_1 = new List<string>();
			PlayerPrefHelperClass.SetString("favorite_scheme", "[]");
		}
	}

	// Token: 0x06009125 RID: 37157 RVA: 0x001D92D4 File Offset: 0x001D74D4
	public static void RegisterKeyToReset(string key)
	{
		PlayerPrefHelperClass.List_0.Add(key);
	}

	// Token: 0x06009126 RID: 37158 RVA: 0x001D92E1 File Offset: 0x001D74E1
	public static void ResetPrefs()
	{
		PlayerPrefHelperClass.Bool_0 = true;
	}

	// Token: 0x06009127 RID: 37159 RVA: 0x001D92E9 File Offset: 0x001D74E9
	public static int GetInt(string variable, int defaultValue = 0)
	{
		return PlayerPrefs.GetInt(variable, defaultValue);
	}

	// Token: 0x06009128 RID: 37160 RVA: 0x001D92F2 File Offset: 0x001D74F2
	public static int GetIntForProfile(string variable, int defaultValue = 0)
	{
		return PlayerPrefHelperClass.GetInt(PlayerPrefHelperClass.smethod_0(variable), defaultValue);
	}

	// Token: 0x06009129 RID: 37161 RVA: 0x001D9300 File Offset: 0x001D7500
	public static bool GetBool(string variable, bool defaultValue = false)
	{
		return PlayerPrefs.GetInt(variable, defaultValue ? 1 : 0) == 1;
	}

	// Token: 0x0600912A RID: 37162 RVA: 0x001D9312 File Offset: 0x001D7512
	public static void SetInt(string variable, int value)
	{
		PlayerPrefs.SetInt(variable, value);
		PlayerPrefs.Save();
	}

	// Token: 0x0600912B RID: 37163 RVA: 0x001D9320 File Offset: 0x001D7520
	public static string GetString(string variable, string value = null)
	{
		return PlayerPrefs.GetString(variable, value);
	}

	// Token: 0x0600912C RID: 37164 RVA: 0x001D9329 File Offset: 0x001D7529
	public static void SetString(string variable, string value)
	{
		PlayerPrefs.SetString(variable, value);
		PlayerPrefs.Save();
	}

	// Token: 0x0600912D RID: 37165 RVA: 0x001D9337 File Offset: 0x001D7537
	public static void SetIntForProfile(string variable, int value)
	{
		PlayerPrefHelperClass.SetInt(PlayerPrefHelperClass.smethod_0(variable), value);
	}

	// Token: 0x0600912E RID: 37166 RVA: 0x001D9345 File Offset: 0x001D7545
	public static void SetBoolForProfile(string variable, bool value)
	{
		PlayerPrefHelperClass.SetBool(PlayerPrefHelperClass.smethod_0(variable), value);
	}

	// Token: 0x0600912F RID: 37167 RVA: 0x001D9353 File Offset: 0x001D7553
	public static bool GetBoolForProfile(string variable, bool defaultValue = false)
	{
		return PlayerPrefHelperClass.GetBool(PlayerPrefHelperClass.smethod_0(variable), defaultValue);
	}

	// Token: 0x06009130 RID: 37168 RVA: 0x001D9361 File Offset: 0x001D7561
	public static void SetStringForProfile(string variable, string value)
	{
		PlayerPrefHelperClass.SetString(PlayerPrefHelperClass.smethod_0(variable), value);
	}

	// Token: 0x06009131 RID: 37169 RVA: 0x001D936F File Offset: 0x001D756F
	public static string GetStringForProfile(string variable, string defaultValue = null)
	{
		return PlayerPrefHelperClass.GetString(PlayerPrefHelperClass.smethod_0(variable), defaultValue);
	}

	// Token: 0x06009132 RID: 37170 RVA: 0x001D937D File Offset: 0x001D757D
	public static void SetBool(string variable, bool value)
	{
		PlayerPrefHelperClass.SetInt(variable, value ? 1 : 0);
	}

	// Token: 0x06009133 RID: 37171 RVA: 0x001D938C File Offset: 0x001D758C
	public static string smethod_0(string variable)
	{
		if (string.IsNullOrEmpty(PlayerPrefHelperClass.String_3))
		{
			throw new Exception("PrefsUtils must be init with ProfileId!");
		}
		return variable + "_" + PlayerPrefHelperClass.String_3;
	}

	// Token: 0x06009134 RID: 37172 RVA: 0x001D93B5 File Offset: 0x001D75B5
	public static bool TryGetFavoriteIndex(string schemeId, out int index)
	{
		index = PlayerPrefHelperClass.List_1.IndexOf(schemeId);
		return index >= 0;
	}

	// Token: 0x06009135 RID: 37173 RVA: 0x004B0A9C File Offset: 0x004AEC9C
	public static void AddFavoriteScheme(string schemeId)
	{
		int num;
		if (PlayerPrefHelperClass.TryGetFavoriteIndex(schemeId, out num))
		{
			return;
		}
		PlayerPrefHelperClass.List_1.Add(schemeId);
		string value = JsonConvert.SerializeObject(PlayerPrefHelperClass.List_1);
		PlayerPrefHelperClass.SetString("favorite_scheme", value);
	}

	// Token: 0x06009136 RID: 37174 RVA: 0x004B0AD8 File Offset: 0x004AECD8
	public static void DeleteFavoriteScheme(string schemeId)
	{
		if (!PlayerPrefHelperClass.List_1.Remove(schemeId))
		{
			return;
		}
		string value = JsonConvert.SerializeObject(PlayerPrefHelperClass.List_1);
		PlayerPrefHelperClass.SetString("favorite_scheme", value);
	}

	// Token: 0x040079A1 RID: 31137
	public const string FAVORITE_QUESTS = "favorite_quests";

	// Token: 0x040079A2 RID: 31138
	[NonSerialized]
	public const string String_0 = "HideoutLightLevel";

	// Token: 0x040079A3 RID: 31139
	[NonSerialized]
	public const string String_1 = "hideout_welcome_shown";

	// Token: 0x040079A4 RID: 31140
	[NonSerialized]
	public const string String_2 = "favorite_scheme";

	// Token: 0x040079A5 RID: 31141
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x040079A6 RID: 31142
	[NonSerialized]
	public static string String_3 = string.Empty;

	// Token: 0x040079A7 RID: 31143
	[NonSerialized]
	public static List<string> List_0 = new List<string>
	{
		"HideoutLightLevel",
		"hideout_welcome_shown",
		"favorite_scheme",
		"favorite_quests"
	};

	// Token: 0x040079A8 RID: 31144
	[NonSerialized]
	public static List<string> List_1 = new List<string>();
}
