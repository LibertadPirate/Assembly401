using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using Sirenix.Utilities;
using UnityEngine;

// Token: 0x0200129F RID: 4767
public abstract class GClass2348
{
	// Token: 0x06009868 RID: 39016 RVA: 0x001DD246 File Offset: 0x001DB446
	public static string FormatSeparate(this float number, string separator = " ")
	{
		return ((double)number).FormatSeparate(separator);
	}

	// Token: 0x06009869 RID: 39017 RVA: 0x001DD250 File Offset: 0x001DB450
	public static string FormatSeparate(this double number, string separator = " ")
	{
		return number.ToString("N0", new NumberFormatInfo
		{
			NumberGroupSeparator = separator
		});
	}

	// Token: 0x0600986A RID: 39018 RVA: 0x001DD26A File Offset: 0x001DB46A
	public static string FormatSeparate(this int number, string separator = " ")
	{
		return number.ToString("N0", new NumberFormatInfo
		{
			NumberGroupSeparator = separator
		});
	}

	// Token: 0x0600986B RID: 39019 RVA: 0x001DD284 File Offset: 0x001DB484
	public static string FormatSeparate(this long number, string separator = " ")
	{
		return number.ToString("N0", new NumberFormatInfo
		{
			NumberGroupSeparator = separator
		});
	}

	// Token: 0x0600986C RID: 39020 RVA: 0x001DD29E File Offset: 0x001DB49E
	public static string Localized(this string id, string prefix = null)
	{
		if (!string.IsNullOrEmpty(prefix))
		{
			id = prefix + "/" + id;
		}
		return LocaleManagerClass.LocaleManagerClass.method_4(id);
	}

	// Token: 0x0600986D RID: 39021 RVA: 0x001DD2C3 File Offset: 0x001DB4C3
	public static string LocalizeAreaName(this EAreaType type)
	{
		return string.Format("hideout_area_{0}_name", (int)type).Localized(null);
	}

	// Token: 0x0600986E RID: 39022 RVA: 0x004C4A88 File Offset: 0x004C2C88
	public static string LocalizedEnum<T>(this T value, string prefix = null) where T : Enum
	{
		Type typeFromHandle = typeof(T);
		return string.Format("{0}/{1}", typeFromHandle.Name, value).Localized(prefix);
	}

	// Token: 0x0600986F RID: 39023 RVA: 0x001DD2DB File Offset: 0x001DB4DB
	public static string LocalizedName(this Item item)
	{
		return item.TemplateId.LocalizedName();
	}

	// Token: 0x06009870 RID: 39024 RVA: 0x001DD2E8 File Offset: 0x001DB4E8
	public static string LocalizedName(this MongoID itemTemplateId)
	{
		return LocaleManagerClass.LocaleManagerClass.method_4(itemTemplateId.ToString() + " Name");
	}

	// Token: 0x06009871 RID: 39025 RVA: 0x001DD30B File Offset: 0x001DB50B
	public static string LocalizedShortName(this Item item)
	{
		return item.TemplateId.LocalizedShortName();
	}

	// Token: 0x06009872 RID: 39026 RVA: 0x001DD318 File Offset: 0x001DB518
	public static string LocalizedShortName(this MongoID itemTemplateId)
	{
		return LocaleManagerClass.LocaleManagerClass.method_4(string.Format("{0} ShortName", itemTemplateId));
	}

	// Token: 0x06009873 RID: 39027 RVA: 0x001DD334 File Offset: 0x001DB534
	public static string LocalizedShort<TEnum>(this TEnum id, EStringCase @case) where TEnum : struct, Enum
	{
		return GClass866<TEnum>.GetName(id).Localized(@case);
	}

	// Token: 0x06009874 RID: 39028 RVA: 0x001DD342 File Offset: 0x001DB542
	public static string Localized<TEnum>(this TEnum id, EStringCase @case = EStringCase.None) where TEnum : struct, Enum
	{
		return id.LocalizationKey<TEnum>().Localized(@case);
	}

	// Token: 0x06009875 RID: 39029 RVA: 0x004C4ABC File Offset: 0x004C2CBC
	public static string Localized<TError>(this TError error) where TError : Error
	{
		InventoryError inventoryError = error as InventoryError;
		if (inventoryError == null)
		{
			return error.ToString().Localized(null);
		}
		return inventoryError.GetLocalizedDescription();
	}

	// Token: 0x06009876 RID: 39030 RVA: 0x004C4AF0 File Offset: 0x004C2CF0
	public static string Localized(this string id, EStringCase @case)
	{
		string text = id.Localized(null);
		switch (@case)
		{
		case EStringCase.Lower:
			return text.ToLower();
		case EStringCase.Upper:
			return text.ToUpper();
		case EStringCase.Camel:
			return text.ToTitleCase();
		default:
			return text;
		}
	}

	// Token: 0x06009877 RID: 39031 RVA: 0x004C4B30 File Offset: 0x004C2D30
	public static string[] Localized(this IReadOnlyList<string> idArray, EStringCase @case = EStringCase.None)
	{
		GClass2348.Class1672 @class = new GClass2348.Class1672();
		@class.@case = @case;
		return idArray.Select(new Func<string, string>(@class.method_0)).ToArray<string>();
	}

	// Token: 0x06009878 RID: 39032 RVA: 0x004C4B64 File Offset: 0x004C2D64
	public static string ParseLocalization(this string original)
	{
		string string_ = LocaleManagerClass.LocaleManagerClass.String_0;
		return GClass2348.smethod_0("<" + string_ + ">", "</" + string_ + ">", original);
	}

	// Token: 0x06009879 RID: 39033 RVA: 0x004C4BA4 File Offset: 0x004C2DA4
	public static string smethod_0(string tag1, string tag2, string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogWarning("Text to parse tag is null");
			return text;
		}
		using (IEnumerator enumerator = new Regex(tag1 + "(.|\\n)*" + tag2, RegexOptions.IgnoreCase).Matches(text).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.ToString().Replace(tag1, "").Replace(tag2, "");
			}
		}
		Debug.LogWarning(string.Concat(new string[]
		{
			"Tags (",
			tag1,
			") and (",
			tag2,
			") has not been found in string [",
			text,
			"]"
		}));
		return text;
	}

	// Token: 0x02002C16 RID: 11286
	[CompilerGenerated]
	public class Class1672
	{
		// Token: 0x06012F7A RID: 77690 RVA: 0x0024623A File Offset: 0x0024443A
		public string method_0(string id)
		{
			return id.Localized(this.@case);
		}

		// Token: 0x0400F8A6 RID: 63654
		public EStringCase @case;
	}
}
