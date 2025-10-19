using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;
using TMPro;
using UnityEngine;

// Token: 0x020012A1 RID: 4769
public class LocaleManagerClass
{
	// Token: 0x170016D8 RID: 5848
	// (get) Token: 0x0600987B RID: 39035 RVA: 0x001DD365 File Offset: 0x001DB565
	public static LocaleManagerClass LocaleManagerClass
	{
		get
		{
			LocaleManagerClass result;
			if ((result = LocaleManagerClass.LocaleManagerClass_1) == null)
			{
				result = (LocaleManagerClass.LocaleManagerClass_1 = new LocaleManagerClass());
			}
			return result;
		}
	}

	// Token: 0x170016D9 RID: 5849
	// (get) Token: 0x0600987C RID: 39036 RVA: 0x004C4C74 File Offset: 0x004C2E74
	public static string DefaultLanguage
	{
		get
		{
			SystemLanguage systemLanguage = Application.systemLanguage;
			if (systemLanguage == SystemLanguage.Dutch)
			{
				return "ge";
			}
			if (systemLanguage == SystemLanguage.French)
			{
				return "fr";
			}
			if (systemLanguage != SystemLanguage.Russian)
			{
				return "en";
			}
			return "ru";
		}
	}

	// Token: 0x170016DA RID: 5850
	// (get) Token: 0x0600987D RID: 39037 RVA: 0x001DD37B File Offset: 0x001DB57B
	// (set) Token: 0x0600987E RID: 39038 RVA: 0x001DD383 File Offset: 0x001DB583
	public IDictionary<string, string> AvailableLanguages { get; set; }

	// Token: 0x170016DB RID: 5851
	// (get) Token: 0x0600987F RID: 39039 RVA: 0x001DD38C File Offset: 0x001DB58C
	// (set) Token: 0x06009880 RID: 39040 RVA: 0x001DD394 File Offset: 0x001DB594
	public string String_0 { get; set; } = "en";

	// Token: 0x06009881 RID: 39041 RVA: 0x004C4CB0 File Offset: 0x004C2EB0
	public LocaleManagerClass()
	{
		this.method_0();
	}

	// Token: 0x06009882 RID: 39042 RVA: 0x004C4D54 File Offset: 0x004C2F54
	public void method_0()
	{
		this.Ienumerable_1 = Resources.LoadAll<TMP_FontAsset>("UI/Fonts");
		this.Ienumerable_0 = this.Ienumerable_1.Where(new Func<TMP_FontAsset, bool>(LocaleManagerClass.Class1673.class1673_0.method_0)).ToList<TMP_FontAsset>();
		this.IreadOnlyDictionary_1 = this.Ienumerable_1.ToDictionary(new Func<TMP_FontAsset, TMP_FontAsset>(LocaleManagerClass.Class1673.class1673_0.method_1), new Func<TMP_FontAsset, List<TMP_FontAsset>>(LocaleManagerClass.Class1673.class1673_0.method_2));
		using (IEnumerator<KeyValuePair<string, string>> enumerator = this.IreadOnlyDictionary_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				LocaleManagerClass.Class1674 @class = new LocaleManagerClass.Class1674();
				KeyValuePair<string, string> keyValuePair = enumerator.Current;
				string text;
				string fontFamily;
				keyValuePair.Deconstruct(out text, out fontFamily);
				string key = text;
				@class.fontFamily = fontFamily;
				TMP_FontAsset tmp_FontAsset = this.Ienumerable_1.FirstOrDefault(new Func<TMP_FontAsset, bool>(@class.method_0));
				if (tmp_FontAsset != null)
				{
					this.Dictionary_1.Add(key, tmp_FontAsset);
				}
			}
		}
		this.IreadOnlyDictionary_2 = this.Ienumerable_1.ToDictionary(new Func<TMP_FontAsset, TMP_FontAsset>(LocaleManagerClass.Class1673.class1673_0.method_3), new Func<TMP_FontAsset, List<TMP_FontAsset>>(this.method_9));
	}

	// Token: 0x06009883 RID: 39043 RVA: 0x001DD39D File Offset: 0x001DB59D
	public void Init(Dictionary<string, string> availableLanguages)
	{
		this.AvailableLanguages = availableLanguages;
	}

	// Token: 0x06009884 RID: 39044 RVA: 0x001DD3A6 File Offset: 0x001DB5A6
	public Action AddLocaleUpdateListener(Action callback)
	{
		return this.BindableEvent_0.Subscribe(callback);
	}

	// Token: 0x06009885 RID: 39045 RVA: 0x004C4EB8 File Offset: 0x004C30B8
	public void UpdateApplicationLanguage()
	{
		if (this.String_1 == this.String_0)
		{
			return;
		}
		if (this.ContainsCulture(this.String_0))
		{
			this.String_1 = this.String_0;
			this.method_1(this.String_1);
		}
		this.BindableEvent_0.Invoke();
	}

	// Token: 0x06009886 RID: 39046 RVA: 0x004C4F0C File Offset: 0x004C310C
	public void method_1(string localeType)
	{
		LocaleManagerClass.Class1675 @class = new LocaleManagerClass.Class1675();
		if (this.Dictionary_1.TryGetValue(localeType, out @class.mainFallBack))
		{
			foreach (KeyValuePair<TMP_FontAsset, List<TMP_FontAsset>> keyValuePair in this.IreadOnlyDictionary_1)
			{
				TMP_FontAsset tmp_FontAsset;
				List<TMP_FontAsset> list;
				keyValuePair.Deconstruct(out tmp_FontAsset, out list);
				TMP_FontAsset key = tmp_FontAsset;
				List<TMP_FontAsset> list2 = list;
				LocaleManagerClass.Class1676 class2 = new LocaleManagerClass.Class1676();
				class2.class1675_0 = @class;
				class2.fallBackCache = this.IreadOnlyDictionary_2[key];
				list2.RemoveAll(new Predicate<TMP_FontAsset>(class2.method_0));
				foreach (TMP_FontAsset tmp_FontAsset2 in class2.fallBackCache)
				{
					if (tmp_FontAsset2 != class2.class1675_0.mainFallBack)
					{
						list2.Add(tmp_FontAsset2);
					}
				}
			}
		}
		foreach (TMP_FontAsset tmp_FontAsset3 in this.Ienumerable_0)
		{
			GClass2347 gclass;
			if (tmp_FontAsset3 != @class.mainFallBack)
			{
				tmp_FontAsset3.ClearFontAssetData(true);
				tmp_FontAsset3.ReadFontAssetDefinition();
			}
			else if (@class.mainFallBack != null && @class.mainFallBack.atlasPopulationMode == AtlasPopulationMode.Dynamic && this.Dictionary_4.TryGetValue(localeType, out gclass))
			{
				foreach (KeyValuePair<string, string> keyValuePair2 in gclass)
				{
					@class.mainFallBack.TryAddCharacters(keyValuePair2.Value, false);
				}
			}
		}
	}

	// Token: 0x06009887 RID: 39047 RVA: 0x001DD3B4 File Offset: 0x001DB5B4
	public bool ContainsMainMenuCulture(string localeId)
	{
		return this.Dictionary_2.ContainsKey(localeId);
	}

	// Token: 0x06009888 RID: 39048 RVA: 0x001DD3C2 File Offset: 0x001DB5C2
	public bool ContainsCulture(string localeId)
	{
		return this.Dictionary_3.ContainsKey(localeId);
	}

	// Token: 0x06009889 RID: 39049 RVA: 0x001DD3D0 File Offset: 0x001DB5D0
	public void UpdateMainMenuLocales(string localeId, GClass2347 newLocale)
	{
		if (!this.Dictionary_2.ContainsKey(localeId))
		{
			this.Dictionary_2.Add(localeId, true);
		}
		this.method_2(localeId, newLocale);
	}

	// Token: 0x0600988A RID: 39050 RVA: 0x001DD3F5 File Offset: 0x001DB5F5
	public void UpdateLocales(string localeId, Dictionary<string, string> newLocale)
	{
		if (!this.Dictionary_3.ContainsKey(localeId))
		{
			this.Dictionary_3.Add(localeId, true);
			this.method_2(localeId, new GClass2347(LocaleManagerClass.Dictionary_0));
		}
		this.method_2(localeId, this.method_3(newLocale));
	}

	// Token: 0x0600988B RID: 39051 RVA: 0x004C50F8 File Offset: 0x004C32F8
	public void method_2(string localeId, GClass2347 newLocale)
	{
		GClass2347 gclass;
		if (this.Dictionary_4.TryGetValue(localeId, out gclass))
		{
			gclass.Merge(newLocale);
			return;
		}
		this.Dictionary_4[localeId] = new GClass2347(newLocale);
	}

	// Token: 0x0600988C RID: 39052 RVA: 0x004C5130 File Offset: 0x004C3330
	public GClass2347 method_3(Dictionary<string, string> dictionary)
	{
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, string> keyValuePair in dictionary)
		{
			try
			{
				dictionary2.Add(keyValuePair.Key, keyValuePair.Value);
			}
			catch (ArgumentException)
			{
				Debug.LogError("<b>Locale</b>. Trying to add duplicate: " + keyValuePair.Key);
			}
		}
		return new GClass2347(dictionary2);
	}

	// Token: 0x0600988D RID: 39053 RVA: 0x001DD431 File Offset: 0x001DB631
	public string method_4(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			return this.method_7(id, this.String_0);
		}
		return id;
	}

	// Token: 0x0600988E RID: 39054 RVA: 0x001DD44A File Offset: 0x001DB64A
	public string method_5(string culture)
	{
		return this.method_7(culture, culture);
	}

	// Token: 0x0600988F RID: 39055 RVA: 0x004C51C4 File Offset: 0x004C33C4
	public bool method_6(string id)
	{
		string text;
		return !string.IsNullOrEmpty(id.Trim()) && this.method_8(id, this.String_0, out text);
	}

	// Token: 0x06009890 RID: 39056 RVA: 0x004C51F0 File Offset: 0x004C33F0
	public string method_7(string id, string locale)
	{
		if (string.IsNullOrEmpty(id.Trim()))
		{
			return id;
		}
		string result;
		if (this.method_8(id, locale, out result))
		{
			return result;
		}
		return id;
	}

	// Token: 0x06009891 RID: 39057 RVA: 0x004C521C File Offset: 0x004C341C
	public bool method_8(string id, string locale, out string localizedValue)
	{
		localizedValue = string.Empty;
		GClass2347 gclass;
		return !string.IsNullOrEmpty(locale) && this.Dictionary_4.TryGetValue(locale, out gclass) && gclass.TryGetValue(id, out localizedValue);
	}

	// Token: 0x06009893 RID: 39059 RVA: 0x001DD454 File Offset: 0x001DB654
	[CompilerGenerated]
	public List<TMP_FontAsset> method_9(TMP_FontAsset font)
	{
		return font.fallbackFontAssetTable.Where(new Func<TMP_FontAsset, bool>(this.method_10)).ToList<TMP_FontAsset>();
	}

	// Token: 0x06009894 RID: 39060 RVA: 0x001DD472 File Offset: 0x001DB672
	[CompilerGenerated]
	public bool method_10(TMP_FontAsset font2)
	{
		return this.Dictionary_1.ContainsValue(font2);
	}

	// Token: 0x04007CDE RID: 31966
	[NonSerialized]
	public const string String_0_1 = "UI/Fonts";

	// Token: 0x04007CDF RID: 31967
	public const string RUSSIAN_LOCALIZATION = "ru";

	// Token: 0x04007CE0 RID: 31968
	public const string ENGLISH_LOCALIZATION = "en";

	// Token: 0x04007CE1 RID: 31969
	public const string FRENCH_LOCALIZATION = "fr";

	// Token: 0x04007CE2 RID: 31970
	public const string GERMAN_LOCALIZATION = "ge";

	// Token: 0x04007CE3 RID: 31971
	[NonSerialized]
	public IReadOnlyDictionary<string, string> IreadOnlyDictionary_0 = new Dictionary<string, string>
	{
		{
			"jp",
			"Meiryo"
		},
		{
			"ch",
			"SimSun"
		},
		{
			"kr",
			"Noto Sans CJK KR"
		}
	};

	// Token: 0x04007CE4 RID: 31972
	[NonSerialized]
	public static Dictionary<string, string> Dictionary_0 = new Dictionary<string, string>
	{
		{
			"Settings/Graphics/DLSSMode",
			"NVIDIA DLSS:"
		},
		{
			"Settings/Graphics/FSRMode",
			"AMD FSR 1.0:"
		},
		{
			"Settings/Graphics/FSR2Mode",
			"AMD FSR 2.2:"
		},
		{
			"Settings/Graphics/FSR3Mode",
			"AMD FSR 3.0:"
		},
		{
			"FXAA",
			"FXAA"
		},
		{
			"TAA",
			"TAA"
		},
		{
			"TAA High",
			"TAA High"
		},
		{
			"PostFX",
			"PostFX"
		},
		{
			"HBAO:",
			"HBAO:"
		},
		{
			"HighQualityColor",
			"HighQualityColor"
		},
		{
			"Resampling:",
			"Resampling:"
		},
		{
			"Mip Streaming",
			"Mip Streaming"
		},
		{
			GClass4050.ERewardGameMode.EFT_PvP.LocalizationKey<GClass4050.ERewardGameMode>() ?? "",
			"PvP"
		},
		{
			GClass4050.ERewardGameMode.EFT_PvE.LocalizationKey<GClass4050.ERewardGameMode>() ?? "",
			"PvE"
		},
		{
			GClass4050.ERewardGameMode.Arena.LocalizationKey<GClass4050.ERewardGameMode>() ?? "",
			"Ar"
		},
		{
			GClass4050.ERewardGameMode.Season.LocalizationKey<GClass4050.ERewardGameMode>() ?? "",
			"Se"
		}
	};

	// Token: 0x04007CE5 RID: 31973
	[NonSerialized]
	public Dictionary<string, TMP_FontAsset> Dictionary_1 = new Dictionary<string, TMP_FontAsset>();

	// Token: 0x04007CE6 RID: 31974
	[NonSerialized]
	public static LocaleManagerClass LocaleManagerClass_1;

	// Token: 0x04007CE7 RID: 31975
	[CompilerGenerated]
	[NonSerialized]
	public IDictionary<string, string> Idictionary_0;

	// Token: 0x04007CE8 RID: 31976
	[NonSerialized]
	public Dictionary<string, bool> Dictionary_2 = new Dictionary<string, bool>();

	// Token: 0x04007CE9 RID: 31977
	[NonSerialized]
	public Dictionary<string, bool> Dictionary_3 = new Dictionary<string, bool>();

	// Token: 0x04007CEA RID: 31978
	[NonSerialized]
	public Dictionary<string, GClass2347> Dictionary_4 = new Dictionary<string, GClass2347>();

	// Token: 0x04007CEB RID: 31979
	[NonSerialized]
	public BindableEvent BindableEvent_0 = new BindableEvent();

	// Token: 0x04007CEC RID: 31980
	[NonSerialized]
	public string String_1 = string.Empty;

	// Token: 0x04007CED RID: 31981
	[NonSerialized]
	public IEnumerable<TMP_FontAsset> Ienumerable_0;

	// Token: 0x04007CEE RID: 31982
	[NonSerialized]
	public IEnumerable<TMP_FontAsset> Ienumerable_1;

	// Token: 0x04007CEF RID: 31983
	[NonSerialized]
	public IReadOnlyDictionary<TMP_FontAsset, List<TMP_FontAsset>> IreadOnlyDictionary_1;

	// Token: 0x04007CF0 RID: 31984
	[NonSerialized]
	public IReadOnlyDictionary<TMP_FontAsset, List<TMP_FontAsset>> IreadOnlyDictionary_2;

	// Token: 0x04007CF1 RID: 31985
	[CompilerGenerated]
	[NonSerialized]
	public string String_2;

	// Token: 0x02002C17 RID: 11287
	[CompilerGenerated]
	[Serializable]
	public class Class1673
	{
		// Token: 0x06012F7D RID: 77693 RVA: 0x0024625C File Offset: 0x0024445C
		public bool method_0(TMP_FontAsset font)
		{
			return font.atlasPopulationMode == AtlasPopulationMode.Dynamic;
		}

		// Token: 0x06012F7E RID: 77694 RVA: 0x00246267 File Offset: 0x00244467
		public TMP_FontAsset method_1(TMP_FontAsset font)
		{
			return font;
		}

		// Token: 0x06012F7F RID: 77695 RVA: 0x0024626A File Offset: 0x0024446A
		public List<TMP_FontAsset> method_2(TMP_FontAsset font)
		{
			return font.fallbackFontAssetTable;
		}

		// Token: 0x06012F80 RID: 77696 RVA: 0x00246272 File Offset: 0x00244472
		public TMP_FontAsset method_3(TMP_FontAsset font)
		{
			return font;
		}

		// Token: 0x0400F8A7 RID: 63655
		public static readonly LocaleManagerClass.Class1673 class1673_0 = new LocaleManagerClass.Class1673();

		// Token: 0x0400F8A8 RID: 63656
		public static Func<TMP_FontAsset, bool> func_0;

		// Token: 0x0400F8A9 RID: 63657
		public static Func<TMP_FontAsset, TMP_FontAsset> func_1;

		// Token: 0x0400F8AA RID: 63658
		public static Func<TMP_FontAsset, List<TMP_FontAsset>> func_2;

		// Token: 0x0400F8AB RID: 63659
		public static Func<TMP_FontAsset, TMP_FontAsset> func_3;
	}

	// Token: 0x02002C18 RID: 11288
	[CompilerGenerated]
	public class Class1674
	{
		// Token: 0x06012F82 RID: 77698 RVA: 0x006AB5C8 File Offset: 0x006A97C8
		public bool method_0(TMP_FontAsset font)
		{
			return font.faceInfo.familyName == this.fontFamily;
		}

		// Token: 0x0400F8AC RID: 63660
		public string fontFamily;
	}

	// Token: 0x02002C19 RID: 11289
	[CompilerGenerated]
	public class Class1675
	{
		// Token: 0x0400F8AD RID: 63661
		public TMP_FontAsset mainFallBack;
	}

	// Token: 0x02002C1A RID: 11290
	[CompilerGenerated]
	public class Class1676
	{
		// Token: 0x06012F85 RID: 77701 RVA: 0x0024628D File Offset: 0x0024448D
		public bool method_0(TMP_FontAsset fallBack)
		{
			return fallBack != this.class1675_0.mainFallBack && this.fallBackCache.Contains(fallBack);
		}

		// Token: 0x0400F8AE RID: 63662
		public List<TMP_FontAsset> fallBackCache;

		// Token: 0x0400F8AF RID: 63663
		public LocaleManagerClass.Class1675 class1675_0;
	}
}
