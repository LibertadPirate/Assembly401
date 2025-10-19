using System;
using System.Collections.Generic;
using System.Numerics;
using EFT.UI;

// Token: 0x02001D6F RID: 7535
public abstract class GClass3743
{
	// Token: 0x0600E68E RID: 59022 RVA: 0x005ACB60 File Offset: 0x005AAD60
	public static TextGameStatsData GetMockData()
	{
		TextGameStatsData textGameStatsData = new TextGameStatsData();
		StatGroup statGroup = new StatGroup("TextGame/Condition");
		ValueMapping[] mappings = new ValueMapping[]
		{
			new ValueMapping
			{
				value = 1,
				localizationKey = "TextGame/Health/1"
			},
			new ValueMapping
			{
				value = 2,
				localizationKey = "TextGame/Health/2"
			},
			new ValueMapping
			{
				value = 3,
				localizationKey = "TextGame/Health/3"
			},
			new ValueMapping
			{
				value = 4,
				localizationKey = "TextGame/Health/4"
			}
		};
		statGroup.AddVariable(new MappedStatVariable("67ffa85848a40959c514dcec", string.Empty, mappings, false));
		textGameStatsData.AddGroup(statGroup);
		StatGroup statGroup2 = new StatGroup("TextGame/Backpack");
		statGroup2.AddVariable(new IntegerStatVariable("688cafa2268a362fce30d569", "storyteller_CountOfCoins", false));
		statGroup2.AddVariable(new BooleanStatVariable("68743ec7d7d9f56c7768229e", "storyteller_HasTheRing", false));
		statGroup2.AddVariable(new BooleanStatVariable("687446163a94c5cbeebd8bde", "storyteller_HasTheSausage", false));
		statGroup2.AddVariable(new BooleanStatVariable("68744f15730024a0f1c677d8", "storyteller_hasTheLetterFromTheHeadman", false));
		statGroup2.AddVariable(new BooleanStatVariable("68776f37abb7935a20933da5", "storyteller_HasTheSword", false));
		statGroup2.AddVariable(new BooleanStatVariable("687ede91e3796d47dcf038ba", "storyteller_HasTheBook", false));
		statGroup2.AddVariable(new BooleanStatVariable("6890bf9a137e6e1bc42ac48a", "storyteller_HasTheKey", false));
		statGroup2.AddVariable(new BooleanStatVariable("6890b7c6276b0e6f756343de", "storyteller_HasTheMirror", false));
		statGroup2.AddVariable(new BooleanStatVariable("6890c1d36ae409558d0ac021", "storyteller_HasTheScroll", false));
		textGameStatsData.AddGroup(statGroup2);
		return textGameStatsData;
	}

	// Token: 0x0400AE8B RID: 44683
	[NonSerialized]
	public const string String_0 = "TarGrad Tales";

	// Token: 0x0400AE8C RID: 44684
	[NonSerialized]
	public const string String_1 = "TextGameLocation/BattleField";

	// Token: 0x0400AE8D RID: 44685
	[NonSerialized]
	public const string String_2 = "TextGameLocation/Village";

	// Token: 0x0400AE8E RID: 44686
	[NonSerialized]
	public const string String_3 = "TextGameLocation/Temple";

	// Token: 0x0400AE8F RID: 44687
	[NonSerialized]
	public const string String_4 = "TextGameLocation/Fort";

	// Token: 0x0400AE90 RID: 44688
	[NonSerialized]
	public const string String_5 = "TextGameLocation/Swamp";

	// Token: 0x0400AE91 RID: 44689
	[NonSerialized]
	public const string String_6 = "TextGameLocation/WitchHouse";

	// Token: 0x0400AE92 RID: 44690
	[NonSerialized]
	public const string String_7 = "TextGameLocation/BurntVillage";

	// Token: 0x0400AE93 RID: 44691
	[NonSerialized]
	public const string String_8 = "TextGameLocation/Targard";

	// Token: 0x0400AE94 RID: 44692
	public static readonly MappedStatVariable MockLocationData = new MappedStatVariable("686b8ff40b96e23fd195f5bc", string.Empty, new ValueMapping[]
	{
		new ValueMapping
		{
			value = 0,
			localizationKey = "TarGrad Tales"
		},
		new ValueMapping
		{
			value = 1,
			localizationKey = "TextGameLocation/BattleField"
		},
		new ValueMapping
		{
			value = 2,
			localizationKey = "TextGameLocation/Village"
		},
		new ValueMapping
		{
			value = 3,
			localizationKey = "TextGameLocation/Temple"
		},
		new ValueMapping
		{
			value = 4,
			localizationKey = "TextGameLocation/Fort"
		},
		new ValueMapping
		{
			value = 5,
			localizationKey = "TextGameLocation/Swamp"
		},
		new ValueMapping
		{
			value = 6,
			localizationKey = "TextGameLocation/WitchHouse"
		},
		new ValueMapping
		{
			value = 7,
			localizationKey = "TextGameLocation/BurntVillage"
		},
		new ValueMapping
		{
			value = 8,
			localizationKey = "TextGameLocation/Targard"
		}
	}, true);

	// Token: 0x0400AE95 RID: 44693
	public static readonly Dictionary<int, GClass3742> Locations = new Dictionary<int, GClass3742>
	{
		{
			1,
			new GClass3742("TextGameLocation/BattleField", new Vector2(287f, -429f), new Vector2(435f, -288f), EMapType.Act1, 1f)
		},
		{
			2,
			new GClass3742("TextGameLocation/Village", new Vector2(757f, -535f), new Vector2(659f, -366f), EMapType.Act1, 1f)
		},
		{
			3,
			new GClass3742("TextGameLocation/Temple", new Vector2(298f, -720f), new Vector2(156f, -597f), EMapType.Act1, 1f)
		},
		{
			4,
			new GClass3742("TextGameLocation/Fort", new Vector2(1118f, -644f), new Vector2(1036f, -531f), EMapType.Act1, 1f)
		},
		{
			5,
			new GClass3742("TextGameLocation/Swamp", new Vector2(262f, -540f), new Vector2(331f, -381f), EMapType.Act2, 1f)
		},
		{
			6,
			new GClass3742("TextGameLocation/WitchHouse", new Vector2(675f, -529f), new Vector2(598f, -408f), EMapType.Act2, 1f)
		},
		{
			7,
			new GClass3742("TextGameLocation/BurntVillage", new Vector2(933f, -725f), new Vector2(1118f, -570f), EMapType.Act2, 1f)
		},
		{
			8,
			new GClass3742("TextGameLocation/Targard", new Vector2(955f, -725f), new Vector2(612f, -513f), EMapType.Act3, 2f)
		}
	};
}
