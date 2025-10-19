using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using BitPacking;
using EFT;
using UnityEngine;

// Token: 0x020001F1 RID: 497
public struct GStruct21
{
	// Token: 0x06000BB0 RID: 2992 RVA: 0x002959F4 File Offset: 0x00293BF4
	public static string smethod_0(string source)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in source)
		{
			string value;
			if (GStruct21.Dictionary_0.TryGetValue(c, out value))
			{
				stringBuilder.Append(value);
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x00295A4C File Offset: 0x00293C4C
	public GStruct21(BotsGroup groupData)
	{
		this.Side = groupData.Side;
		this.Requests = groupData.RequestsController.RequestsCount;
		this.DeadBodies = groupData.DeadBodiesController.BodiesCount;
		this.Members = groupData.MembersCount;
		this.Enemies = groupData.Enemies.Keys.Count;
		this.ActiveEnemies = groupData.CurrentEnemies.ActiveEnemies;
		this.DangerArea = groupData.DangerAreasCount;
		this.PlacesForCheckCount = groupData.PlacesForCheck.Count;
		this.name = groupData.Name;
		List<IPlayer> list = new List<IPlayer>();
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in groupData.Enemies.Where(new Func<KeyValuePair<IPlayer, BotSettingsClass>, bool>(GStruct21.Class133.class133_0.method_0)))
		{
			list.Add(keyValuePair.Key);
		}
		this.enemiesCount = list.Count;
		this.powers = new float[this.enemiesCount];
		this.ids = new string[this.enemiesCount];
		for (int i = 0; i < list.Count; i++)
		{
			IPlayer player = list[i];
			this.ids[i] = player.Profile.Id;
			this.powers[i] = player.AIData.PowerOfEquipment;
		}
		this.members = new string[groupData.MembersCount];
		this.enemies = new string[groupData.Enemies.Count];
		this.neutrals = new string[groupData.Neutrals.Count];
		this.allies = new string[groupData.AllyCount];
		for (int j = 0; j < groupData.MembersCount; j++)
		{
			this.members[j] = GStruct21.ConvertToLatinic(groupData.Member(j).name);
		}
		for (int k = 0; k < groupData.AllyCount; k++)
		{
			if (groupData.Allies[k].AIData != null && groupData.Allies[k].AIData.IsAI)
			{
				this.allies[k] = GStruct21.ConvertToLatinic(groupData.Allies[k].AIData.BotOwner.name);
			}
			else
			{
				this.allies[k] = GStruct21.ConvertToLatinic(groupData.Allies[k].Profile.Nickname);
			}
		}
		int num = 0;
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair2 in groupData.Enemies)
		{
			if (keyValuePair2.Value.Player.AIData != null && keyValuePair2.Value.Player.AIData.IsAI)
			{
				this.enemies[num] = GStruct21.ConvertToLatinic(keyValuePair2.Value.Player.AIData.BotOwner.name);
			}
			else
			{
				this.enemies[num] = GStruct21.ConvertToLatinic(keyValuePair2.Value.Player.Profile.Nickname);
			}
			num++;
		}
		num = 0;
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair3 in groupData.Neutrals)
		{
			if (keyValuePair3.Value.Player.AIData != null && keyValuePair3.Value.Player.AIData.IsAI)
			{
				this.neutrals[num] = GStruct21.ConvertToLatinic(keyValuePair3.Value.Player.AIData.BotOwner.name);
			}
			else
			{
				this.neutrals[num] = GStruct21.ConvertToLatinic(keyValuePair3.Value.Player.Profile.Nickname);
			}
			num++;
		}
	}

	// Token: 0x06000BB2 RID: 2994 RVA: 0x00295E68 File Offset: 0x00294068
	public static string ConvertToLatinic(string toConvert)
	{
		string result;
		if (GStruct21.Dictionary_1.TryGetValue(toConvert, out result))
		{
			return result;
		}
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in toConvert)
		{
			if (c >= 'a' && c <= 'z')
			{
				stringBuilder.Append(c);
			}
			else
			{
				flag = true;
				string value;
				if (GStruct21.Dictionary_0.TryGetValue(c, out value))
				{
					stringBuilder.Append(value);
				}
			}
		}
		string text;
		if (flag)
		{
			text = stringBuilder.ToString();
		}
		else
		{
			text = toConvert;
		}
		GStruct21.Dictionary_1.Add(toConvert, text);
		return text;
	}

	// Token: 0x06000BB3 RID: 2995 RVA: 0x00295EFC File Offset: 0x002940FC
	public string MessageInfo()
	{
		return string.Format("{0}   M: {1} Enemies: {2}({3}) Check: {4}  B:{5}  R:{6} Side:{7} DA:{8}", new object[]
		{
			this.name,
			this.Members,
			this.Enemies,
			this.ActiveEnemies,
			this.PlacesForCheckCount,
			this.DeadBodies,
			this.Requests,
			this.Side.ToString(),
			this.DangerArea
		});
	}

	// Token: 0x06000BB4 RID: 2996 RVA: 0x00295F9C File Offset: 0x0029419C
	public static void Serialize(GStruct21 data, GInterface131 stream)
	{
		stream.WriteLimitedString(data.name, ' ', 'z', BitPackingTag.DebugGroupStructName, new uint?(1600U));
		stream.WriteLimitedInt32(data.Enemies, 0, 63, BitPackingTag.DebugGroupStructA);
		stream.WriteLimitedInt32(data.ActiveEnemies, 0, 63, BitPackingTag.DebugGroupStructG);
		stream.WriteLimitedInt32(data.DangerArea, 0, 63, BitPackingTag.DebugGroupStructF);
		stream.WriteLimitedInt32(data.Members, 0, 63, BitPackingTag.DebugGroupStructB);
		stream.WriteLimitedInt32(Mathf.Clamp(data.PlacesForCheckCount, 0, 510), 0, 511, BitPackingTag.DebugGroupStructC);
		stream.WriteLimitedInt32((int)data.Side, 0, 8, BitPackingTag.DebugGroupStructD);
		stream.Write(data.enemiesCount);
		for (int i = 0; i < data.enemiesCount; i++)
		{
			stream.WriteLimitedString(data.ids[i], ' ', 'z', BitPackingTag.DebugGroupStructEnemiesCountId, new uint?(1600U));
			stream.Write((int)data.powers[i]);
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = 0; j < data.members.Length; j++)
		{
			stringBuilder.Append(data.members[j]);
			stringBuilder.Append(" ");
		}
		stream.WriteLimitedString(stringBuilder.ToString(), ' ', 'z', BitPackingTag.DebugGroupStructGE, new uint?(1600U));
		stringBuilder.Clear();
		for (int k = 0; k < data.enemies.Length; k++)
		{
			stringBuilder.Append(data.enemies[k]);
			stringBuilder.Append(" ");
		}
		stream.WriteLimitedString(stringBuilder.ToString(), ' ', 'z', BitPackingTag.DebugGroupStructGE, new uint?(1600U));
		stringBuilder.Clear();
		for (int l = 0; l < data.neutrals.Length; l++)
		{
			stringBuilder.Append(data.neutrals[l]);
			stringBuilder.Append(" ");
		}
		stream.WriteLimitedString(stringBuilder.ToString(), ' ', 'z', BitPackingTag.DebugGroupStructGN, new uint?(1600U));
		stringBuilder.Clear();
		for (int m = 0; m < data.allies.Length; m++)
		{
			stringBuilder.Append(data.allies[m]);
			stringBuilder.Append(" ");
		}
		stream.WriteLimitedString(stringBuilder.ToString(), ' ', 'z', BitPackingTag.DebugGroupStructGA, new uint?(1600U));
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x002961D8 File Offset: 0x002943D8
	public static GStruct21 Deserialize(IDataReader stream)
	{
		GStruct21 gstruct = default(GStruct21);
		gstruct.name = stream.ReadLimitedString(' ', 'z', new uint?(1600U));
		gstruct.Enemies = stream.ReadLimitedInt32(0, 63);
		gstruct.ActiveEnemies = stream.ReadLimitedInt32(0, 63);
		gstruct.DangerArea = stream.ReadLimitedInt32(0, 63);
		gstruct.Members = stream.ReadLimitedInt32(0, 63);
		gstruct.PlacesForCheckCount = stream.ReadLimitedInt32(0, 511);
		gstruct.Side = (EPlayerSide)stream.ReadLimitedInt32(0, 8);
		gstruct.enemiesCount = stream.ReadInt32();
		gstruct.ids = new string[gstruct.enemiesCount];
		gstruct.powers = new float[gstruct.enemiesCount];
		for (int i = 0; i < gstruct.enemiesCount; i++)
		{
			gstruct.ids[i] = stream.ReadLimitedString(' ', 'z', new uint?(1600U));
			gstruct.powers[i] = (float)stream.ReadInt32();
		}
		string text = stream.ReadLimitedString(' ', 'z', new uint?(1600U));
		string text2 = stream.ReadLimitedString(' ', 'z', new uint?(1600U));
		string text3 = stream.ReadLimitedString(' ', 'z', new uint?(1600U));
		string text4 = stream.ReadLimitedString(' ', 'z', new uint?(1600U));
		gstruct.members = text.Split(' ', StringSplitOptions.None);
		gstruct.enemies = text2.Split(' ', StringSplitOptions.None);
		gstruct.neutrals = text3.Split(' ', StringSplitOptions.None);
		gstruct.allies = text4.Split(' ', StringSplitOptions.None);
		return gstruct;
	}

	// Token: 0x04000A43 RID: 2627
	public static List<string> GroupsNames = new List<string>
	{
		"Alpha",
		"Beta",
		"Gamma",
		"Delta",
		"Epsilon",
		"Zeta",
		"Eta",
		"Theta",
		"Iota ",
		"Kappa",
		"Lambda",
		"Mu",
		"Nu",
		"Xi",
		"Omicron",
		"Pi",
		"Rho",
		"Sigma",
		"Tau",
		"Upsilon",
		"Phi",
		"Chi",
		"Psi",
		"Omega"
	};

	// Token: 0x04000A44 RID: 2628
	[NonSerialized]
	public static Dictionary<char, string> Dictionary_0 = new Dictionary<char, string>
	{
		{
			'а',
			"a"
		},
		{
			'б',
			"b"
		},
		{
			'в',
			"v"
		},
		{
			'г',
			"g"
		},
		{
			'д',
			"d"
		},
		{
			'е',
			"e"
		},
		{
			'ё',
			"yo"
		},
		{
			'ж',
			"zh"
		},
		{
			'з',
			"z"
		},
		{
			'и',
			"i"
		},
		{
			'й',
			"j"
		},
		{
			'к',
			"k"
		},
		{
			'л',
			"l"
		},
		{
			'м',
			"m"
		},
		{
			'н',
			"n"
		},
		{
			'о',
			"o"
		},
		{
			'п',
			"p"
		},
		{
			'р',
			"r"
		},
		{
			'с',
			"s"
		},
		{
			'т',
			"t"
		},
		{
			'у',
			"u"
		},
		{
			'ф',
			"f"
		},
		{
			'х',
			"h"
		},
		{
			'ц',
			"c"
		},
		{
			'ч',
			"ch"
		},
		{
			'ш',
			"sh"
		},
		{
			'щ',
			"sch"
		},
		{
			'ъ',
			"j"
		},
		{
			'ы',
			"i"
		},
		{
			'ь',
			"j"
		},
		{
			'э',
			"e"
		},
		{
			'ю',
			"yu"
		},
		{
			'я',
			"ya"
		},
		{
			'А',
			"A"
		},
		{
			'Б',
			"B"
		},
		{
			'В',
			"V"
		},
		{
			'Г',
			"G"
		},
		{
			'Д',
			"D"
		},
		{
			'Е',
			"E"
		},
		{
			'Ё',
			"Yo"
		},
		{
			'Ж',
			"Zh"
		},
		{
			'З',
			"Z"
		},
		{
			'И',
			"I"
		},
		{
			'Й',
			"J"
		},
		{
			'К',
			"K"
		},
		{
			'Л',
			"L"
		},
		{
			'М',
			"M"
		},
		{
			'Н',
			"N"
		},
		{
			'О',
			"O"
		},
		{
			'П',
			"P"
		},
		{
			'Р',
			"R"
		},
		{
			'С',
			"S"
		},
		{
			'Т',
			"T"
		},
		{
			'У',
			"U"
		},
		{
			'Ф',
			"F"
		},
		{
			'Х',
			"H"
		},
		{
			'Ц',
			"C"
		},
		{
			'Ч',
			"Ch"
		},
		{
			'Ш',
			"Sh"
		},
		{
			'Щ',
			"Sch"
		},
		{
			'Ъ',
			"J"
		},
		{
			'Ы',
			"I"
		},
		{
			'Ь',
			"J"
		},
		{
			'Э',
			"E"
		},
		{
			'Ю',
			"Yu"
		},
		{
			'Я',
			"Ya"
		}
	};

	// Token: 0x04000A45 RID: 2629
	public EPlayerSide Side;

	// Token: 0x04000A46 RID: 2630
	public string name;

	// Token: 0x04000A47 RID: 2631
	public int Members;

	// Token: 0x04000A48 RID: 2632
	public int Enemies;

	// Token: 0x04000A49 RID: 2633
	public int ActiveEnemies;

	// Token: 0x04000A4A RID: 2634
	public int Requests;

	// Token: 0x04000A4B RID: 2635
	public int DeadBodies;

	// Token: 0x04000A4C RID: 2636
	public int PlacesForCheckCount;

	// Token: 0x04000A4D RID: 2637
	public int DangerArea;

	// Token: 0x04000A4E RID: 2638
	public int enemiesCount;

	// Token: 0x04000A4F RID: 2639
	public float[] powers;

	// Token: 0x04000A50 RID: 2640
	public string[] ids;

	// Token: 0x04000A51 RID: 2641
	public string[] members;

	// Token: 0x04000A52 RID: 2642
	public string[] enemies;

	// Token: 0x04000A53 RID: 2643
	public string[] neutrals;

	// Token: 0x04000A54 RID: 2644
	public string[] allies;

	// Token: 0x04000A55 RID: 2645
	[NonSerialized]
	public static Dictionary<string, string> Dictionary_1 = new Dictionary<string, string>();

	// Token: 0x02002235 RID: 8757
	[CompilerGenerated]
	[Serializable]
	public class Class133
	{
		// Token: 0x06010DB2 RID: 69042 RVA: 0x0022F450 File Offset: 0x0022D650
		public bool method_0(KeyValuePair<IPlayer, BotSettingsClass> x)
		{
			return x.Value.IsHaveSeen;
		}

		// Token: 0x0400D020 RID: 53280
		public static readonly GStruct21.Class133 class133_0 = new GStruct21.Class133();

		// Token: 0x0400D021 RID: 53281
		public static Func<KeyValuePair<IPlayer, BotSettingsClass>, bool> func_0;
	}
}
