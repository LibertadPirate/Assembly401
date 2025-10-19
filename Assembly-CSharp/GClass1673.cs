using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

// Token: 0x02000F23 RID: 3875
public abstract class GClass1673
{
	// Token: 0x0600787E RID: 30846 RVA: 0x001C8D1B File Offset: 0x001C6F1B
	public static bool IsNullOrEmpty(this string @string)
	{
		return string.IsNullOrEmpty(@string);
	}

	// Token: 0x0600787F RID: 30847 RVA: 0x00461A68 File Offset: 0x0045FC68
	public static string ReplaceFirst(this string text, string search, string replace)
	{
		int num = text.IndexOf(search, StringComparison.Ordinal);
		if (num < 0)
		{
			return text;
		}
		return text.Substring(0, num) + replace + text.Substring(num + search.Length);
	}

	// Token: 0x06007880 RID: 30848 RVA: 0x001C8D23 File Offset: 0x001C6F23
	public static string Yellow(this string input)
	{
		return "<color=yellow>" + input + "</color>";
	}

	// Token: 0x06007881 RID: 30849 RVA: 0x001C8D35 File Offset: 0x001C6F35
	public static string Red(this string input)
	{
		return "<color=red>" + input + "</color>";
	}

	// Token: 0x06007882 RID: 30850 RVA: 0x001C8D47 File Offset: 0x001C6F47
	public static string Green(this string input)
	{
		return "<color=green>" + input + "</color>";
	}

	// Token: 0x06007883 RID: 30851 RVA: 0x001C8D59 File Offset: 0x001C6F59
	public static string Blue(this string input)
	{
		return "<color=blue>" + input + "</color>";
	}

	// Token: 0x06007884 RID: 30852 RVA: 0x001C8D6B File Offset: 0x001C6F6B
	public static void CopyToClipboard(this string s)
	{
		GUIUtility.systemCopyBuffer = s;
	}

	// Token: 0x06007885 RID: 30853 RVA: 0x00461AA0 File Offset: 0x0045FCA0
	public static void SetMonospaceText(this TMP_Text textField, string text, bool onlyDigits = true)
	{
		if (string.IsNullOrEmpty(text))
		{
			textField.text = text;
			return;
		}
		TMP_TextInfo textInfo = textField.GetTextInfo(text);
		TMP_CharacterInfo[] characterInfo = textInfo.characterInfo;
		StringBuilder stringBuilder = new StringBuilder(text);
		bool flag = false;
		float num = 0f;
		int num2 = 0;
		for (int i = textInfo.characterCount - 1; i >= 0; i--)
		{
			TMP_CharacterInfo tmp_CharacterInfo = characterInfo[i];
			if (tmp_CharacterInfo.isVisible)
			{
				if (onlyDigits && !char.IsDigit(tmp_CharacterInfo.character))
				{
					if (flag)
					{
						stringBuilder.Insert(num2, string.Format("<mspace={0:F2}em>", num));
						flag = false;
					}
				}
				else
				{
					TMP_FontAsset fontAsset = tmp_CharacterInfo.fontAsset;
					float num3;
					if (!GClass1673.Dictionary_0.TryGetValue(fontAsset, out num3))
					{
						num3 = GClass1673.smethod_0(fontAsset);
					}
					if ((tmp_CharacterInfo.style & FontStyles.Bold) != FontStyles.Normal)
					{
						num3 += fontAsset.boldSpacing / 100f;
					}
					num2 = tmp_CharacterInfo.index;
					if (!flag)
					{
						stringBuilder.Insert(num2 + 1, "</mspace>");
						num = num3;
						flag = true;
					}
					else if (!num.ApproxEquals(num3))
					{
						stringBuilder.Insert(num2 + 1, string.Format("</mspace><mspace={0:F2}em>", num));
						num = num3;
					}
				}
			}
		}
		if (flag)
		{
			stringBuilder.Insert(0, string.Format("<mspace={0:F2}em>", num));
		}
		text = stringBuilder.ToString();
		textField.GetTextInfo(text);
		textField.text = text;
	}

	// Token: 0x06007886 RID: 30854 RVA: 0x00461C04 File Offset: 0x0045FE04
	public static float smethod_0(TMP_FontAsset fontAsset)
	{
		float num = 0f;
		foreach (char key in "0123456789")
		{
			TMP_Character tmp_Character;
			if (fontAsset.characterLookupTable.TryGetValue((uint)key, out tmp_Character))
			{
				float val = tmp_Character.glyph.metrics.width / (float)fontAsset.faceInfo.pointSize;
				num = Math.Max(num, val);
			}
		}
		GClass1673.Dictionary_0.Add(fontAsset, num);
		return num;
	}

	// Token: 0x06007887 RID: 30855 RVA: 0x001C8D73 File Offset: 0x001C6F73
	public static string ConvertToMonospace(this string text, bool onlyDigits = true)
	{
		if (!onlyDigits)
		{
			return "<mspace=0.6em>" + text + "</mspace>";
		}
		return GClass1673.Regex_0.Replace(text, "$1<mspace=0.6em>$2</mspace>$3");
	}

	// Token: 0x06007888 RID: 30856 RVA: 0x00461C84 File Offset: 0x0045FE84
	public static string ToEscapedLiteral(this string input)
	{
		string result;
		using (StringWriter stringWriter = new StringWriter())
		{
			using (CodeDomProvider codeDomProvider = CodeDomProvider.CreateProvider("CSharp"))
			{
				codeDomProvider.GenerateCodeFromExpression(new CodePrimitiveExpression(input), stringWriter, null);
				result = stringWriter.ToString();
			}
		}
		return result;
	}

	// Token: 0x06007889 RID: 30857 RVA: 0x001C8D99 File Offset: 0x001C6F99
	public static bool EqualsAndNotNull(this string s1, string s2)
	{
		return !string.IsNullOrEmpty(s1) && s1.Equals(s2);
	}

	// Token: 0x0600788A RID: 30858 RVA: 0x00461CEC File Offset: 0x0045FEEC
	public static string ConvertToResourceLocation(this string s)
	{
		return new StringBuilder(s).Replace("/files", "UI").Replace("/achievement/", "/Icons/achievements/").Replace("/handbook/", "/Icons/handbook/").Replace("/Hideout/", "/Icons/Hideout/").Replace("/CONTENT/banners/", "/Banners/").Replace(".png", "").Replace(".jpg", "").ToString();
	}

	// Token: 0x0600788B RID: 30859 RVA: 0x001C8DAC File Offset: 0x001C6FAC
	public static string SetColor(this string s, Color color)
	{
		return string.Concat(new string[]
		{
			"<color=",
			color.GetRichTextColor(),
			">",
			s,
			"</color>"
		});
	}

	// Token: 0x0600788C RID: 30860 RVA: 0x001C8DDE File Offset: 0x001C6FDE
	public static void Append(this StringBuilder builder, string text, Color color)
	{
		builder.AppendFormat("<color={0}>{1}</color>", color.GetRichTextColor(), text);
	}

	// Token: 0x0600788D RID: 30861 RVA: 0x001C8DF3 File Offset: 0x001C6FF3
	public static void AppendLine(this StringBuilder builder, string text, Color color)
	{
		builder.AppendFormat("<color={0}>{1}</color>\n", color.GetRichTextColor(), text);
	}

	// Token: 0x0600788E RID: 30862 RVA: 0x001C8E08 File Offset: 0x001C7008
	public static void AppendLabeledValue(this StringBuilder builder, string label, string data, Color labelColor, Color dataColor, bool labelEnabled = true)
	{
		builder.AppendLabeledValue(label, data, labelColor.GetRichTextColor(), dataColor.GetRichTextColor(), labelEnabled);
	}

	// Token: 0x0600788F RID: 30863 RVA: 0x001C8E21 File Offset: 0x001C7021
	public static void AppendLabeledValue(this StringBuilder builder, string label, string data, string labelColor, Color dataColor, bool labelEnabled = true)
	{
		builder.AppendLabeledValue(label, data, labelColor, dataColor.GetRichTextColor(), labelEnabled);
	}

	// Token: 0x06007890 RID: 30864 RVA: 0x001C8E35 File Offset: 0x001C7035
	public static void AppendLabeledValue(this StringBuilder builder, string label, string data, Color labelColor, string dataColor, bool labelEnabled = true)
	{
		builder.AppendLabeledValue(label, data, labelColor.GetRichTextColor(), dataColor, labelEnabled);
	}

	// Token: 0x06007891 RID: 30865 RVA: 0x001C8E49 File Offset: 0x001C7049
	public static void AppendLabeledValue(this StringBuilder builder, string label, string data, string labelColor, string dataColor, bool labelEnabled = true)
	{
		if (labelEnabled)
		{
			builder.AppendFormat("<color={0}>{1}:</color>", labelColor, label);
		}
		builder.AppendFormat("<color={0}>{1}</color>\n", dataColor, data);
	}

	// Token: 0x06007892 RID: 30866 RVA: 0x00461D70 File Offset: 0x0045FF70
	public static string ToStringReduceThousands(this int num)
	{
		if (num >= 100000)
		{
			return (num / 1000).ToString() + "K";
		}
		return num.ToString();
	}

	// Token: 0x06007893 RID: 30867 RVA: 0x001C8E6C File Offset: 0x001C706C
	public static string Capitalize(this string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		input = input.ToLower();
		return string.Format("{0}{1}", char.ToUpper(input[0]), input.Substring(1));
	}

	// Token: 0x06007894 RID: 30868 RVA: 0x00461DA8 File Offset: 0x0045FFA8
	public static string ToPascalCase(this string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		return string.Join("", input.Split(new char[]
		{
			'_'
		}, StringSplitOptions.RemoveEmptyEntries).Select(new Func<string, string>(GClass1673.Class1089.class1089_0.method_0)));
	}

	// Token: 0x06007895 RID: 30869 RVA: 0x001C8EA4 File Offset: 0x001C70A4
	public static bool IsPunctuation(char character)
	{
		return character == '.' || character == ',' || character == '!' || character == '?' || character == ':' || character == ';';
	}

	// Token: 0x06007896 RID: 30870 RVA: 0x001C8EC6 File Offset: 0x001C70C6
	public static string SplitByCapitalLetters(this string input)
	{
		return Regex.Replace(input, "(?<=[a-z])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", " ");
	}

	// Token: 0x04006606 RID: 26118
	[NonSerialized]
	public const string String_0 = "0123456789";

	// Token: 0x04006607 RID: 26119
	[NonSerialized]
	public static Dictionary<TMP_FontAsset, float> Dictionary_0 = new Dictionary<TMP_FontAsset, float>();

	// Token: 0x04006608 RID: 26120
	[NonSerialized]
	public static Regex Regex_0 = new Regex("(\\D*)(\\d+)(\\D*)");

	// Token: 0x02002885 RID: 10373
	[CompilerGenerated]
	[Serializable]
	public class Class1089
	{
		// Token: 0x0601207D RID: 73853 RVA: 0x0067A788 File Offset: 0x00678988
		public string method_0(string part)
		{
			if (part.Length != 0)
			{
				return char.ToUpper(part[0]).ToString() + ((part.Length > 1) ? part.Substring(1).ToLowerInvariant() : "");
			}
			return "";
		}

		// Token: 0x0400E8E2 RID: 59618
		public static readonly GClass1673.Class1089 class1089_0 = new GClass1673.Class1089();

		// Token: 0x0400E8E3 RID: 59619
		public static Func<string, string> func_0;
	}
}
