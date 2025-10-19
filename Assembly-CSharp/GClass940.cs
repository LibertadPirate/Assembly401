using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

// Token: 0x02000834 RID: 2100
public class GClass940
{
	// Token: 0x0600443E RID: 17470 RVA: 0x0037BF14 File Offset: 0x0037A114
	public static string SeparateNumericString(string str)
	{
		string text = "";
		int num = 0;
		if (str.Length % 3 == 0)
		{
			num = 3;
		}
		else if (str.Length % 3 == 2)
		{
			num = 2;
		}
		else if (str.Length % 3 == 1)
		{
			num = 1;
		}
		int i = 0;
		while (i < str.Length)
		{
			if (i == 0 && str.Length % 3 != 0)
			{
				text = text + str.Substring(i, num) + " ";
				i += num;
			}
			else
			{
				text = text + str.Substring(i, 3) + " ";
				i += 3;
			}
		}
		return text;
	}

	// Token: 0x0600443F RID: 17471 RVA: 0x0037BFA0 File Offset: 0x0037A1A0
	public static string KFormat(int value)
	{
		if (value < 1000)
		{
			return value.ToString();
		}
		return (value / 1000).ToString() + "k";
	}

	// Token: 0x06004440 RID: 17472 RVA: 0x001A50E2 File Offset: 0x001A32E2
	public static string GetTag(string tag)
	{
		if (string.IsNullOrEmpty(tag))
		{
			return string.Empty;
		}
		if (tag.Length == 0)
		{
			return string.Empty;
		}
		if (tag[0] == '[')
		{
			return tag.Substring(9);
		}
		return tag;
	}

	// Token: 0x06004441 RID: 17473 RVA: 0x0037BFD8 File Offset: 0x0037A1D8
	public static Color GetTagColor(string tag)
	{
		try
		{
			string text = tag.Substring(2, 6);
			float num = (float)Convert.ToInt32(text.Substring(0, 2), 16);
			float num2 = (float)Convert.ToInt32(text.Substring(2, 2), 16);
			float num3 = (float)Convert.ToInt32(text.Substring(4, 2), 16);
			return new Color(num / 256f, num2 / 256f, num3 / 256f, 1f);
		}
		catch (Exception exception)
		{
			Debug.Log("Something wrong in Helpers.GetTagColor().");
			Debug.LogException(exception);
		}
		return default(Color);
	}

	// Token: 0x06004442 RID: 17474 RVA: 0x0037C070 File Offset: 0x0037A270
	public static string GetTagHexColor(string tag)
	{
		try
		{
			string str = tag.Substring(2, 6);
			return "#" + str;
		}
		catch (Exception exception)
		{
			Debug.Log("Something wrong in Helpers.GetTagColor().");
			Debug.LogException(exception);
		}
		return "#FFFFFF";
	}

	// Token: 0x06004443 RID: 17475 RVA: 0x0037C0BC File Offset: 0x0037A2BC
	public static Color HexToColor(string hexColor, float alpha = 1f)
	{
		if ((double)alpha > 1.0)
		{
			alpha = 1f;
		}
		if ((double)alpha < 0.0)
		{
			alpha = 0f;
		}
		float num = (float)Convert.ToInt32(hexColor.Substring(0, 2), 16);
		float num2 = (float)Convert.ToInt32(hexColor.Substring(2, 2), 16);
		float num3 = (float)Convert.ToInt32(hexColor.Substring(4, 2), 16);
		return new Color(num / 256f, num2 / 256f, num3 / 256f, alpha);
	}

	// Token: 0x06004444 RID: 17476 RVA: 0x0037C144 File Offset: 0x0037A344
	public static string ColoredTag(string tag)
	{
		if (string.IsNullOrEmpty(tag))
		{
			return string.Empty;
		}
		if (!tag.Contains("[#"))
		{
			return tag;
		}
		string text = tag.Substring(1, 7);
		return string.Concat(new string[]
		{
			"<color=",
			text,
			">",
			tag.Substring(9),
			"</color>"
		});
	}

	// Token: 0x06004445 RID: 17477 RVA: 0x001A5115 File Offset: 0x001A3315
	public static string ColoredLog(object obj, string color = "#00FF00")
	{
		return string.Concat(new string[]
		{
			"<b><color=",
			color,
			">Log: </color> ",
			(obj != null) ? obj.ToString() : null,
			"</b>"
		});
	}

	// Token: 0x06004446 RID: 17478 RVA: 0x0037C1AC File Offset: 0x0037A3AC
	public static void Hint(Rect onHoverRect, string hint, GUIStyle style, GClass940.HintAlignment alignment = GClass940.HintAlignment.Left, float xOffset = 0f, float yOffset = 0f)
	{
		if (!onHoverRect.Contains(Event.current.mousePosition))
		{
			return;
		}
		Rect position = default(Rect);
		style.wordWrap = true;
		GUI.Label(position, hint, style);
	}

	// Token: 0x06004447 RID: 17479 RVA: 0x001A514D File Offset: 0x001A334D
	public static void HintList(Rect onHoverRect, List<string> list, GUIStyle style, bool left = false, float xOffset = 0f, float yOffset = 0f)
	{
		if (!onHoverRect.Contains(Event.current.mousePosition))
		{
			return;
		}
		if (list != null)
		{
			int count = list.Count;
		}
	}

	// Token: 0x06004448 RID: 17480 RVA: 0x001A516D File Offset: 0x001A336D
	public static string ColoredText(object text, string color = "#FFFFFF")
	{
		return string.Concat(new string[]
		{
			"<color=",
			color,
			">",
			text.ToString(),
			"</color>"
		});
	}

	// Token: 0x06004449 RID: 17481 RVA: 0x0037C1E4 File Offset: 0x0037A3E4
	public static string HexOnly(string str)
	{
		string pattern = "[^a-fA-F0-9]";
		string replacement = "";
		return new Regex(pattern).Replace(str, replacement);
	}

	// Token: 0x0600444A RID: 17482 RVA: 0x0037C20C File Offset: 0x0037A40C
	public static string FixedNickname(string editableName, string currentName)
	{
		if (editableName == currentName)
		{
			return currentName;
		}
		Regex regex = new Regex("[^a-zA-Zа-яА-Я0-9]");
		if (GClass940.smethod_0(editableName) == GClass940.Languages.En)
		{
			regex = new Regex("[^a-zA-Z0-9]");
		}
		if (GClass940.smethod_0(editableName) == GClass940.Languages.Ru)
		{
			regex = new Regex("[^а-яА-Я0-9]");
		}
		return regex.Replace(editableName, "");
	}

	// Token: 0x0600444B RID: 17483 RVA: 0x0037C268 File Offset: 0x0037A468
	public static GClass940.Languages smethod_0(string s)
	{
		foreach (char c in s)
		{
			if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
			{
				return GClass940.Languages.En;
			}
			if ((c >= 'а' && c <= 'я') || (c >= 'А' && c <= 'Я'))
			{
				return GClass940.Languages.Ru;
			}
		}
		return GClass940.Languages.Any;
	}

	// Token: 0x0600444C RID: 17484 RVA: 0x0037C2CC File Offset: 0x0037A4CC
	public static bool IsPositionInsideCollider(Collider collider, Vector3 position)
	{
		return (collider.ClosestPoint(position) - position).sqrMagnitude < Mathf.Epsilon * Mathf.Epsilon;
	}

	// Token: 0x0600444D RID: 17485 RVA: 0x0037C2FC File Offset: 0x0037A4FC
	public static bool IsPositionIdentical(Vector3 posA, Vector3 posB, float epsilon = 1.1754944E-38f)
	{
		return (posA - posB).sqrMagnitude < epsilon * epsilon;
	}

	// Token: 0x0200251B RID: 9499
	public enum HintAlignment
	{
		// Token: 0x0400DAF1 RID: 56049
		Left,
		// Token: 0x0400DAF2 RID: 56050
		Rigth
	}

	// Token: 0x0200251C RID: 9500
	public enum Languages
	{
		// Token: 0x0400DAF4 RID: 56052
		Any,
		// Token: 0x0400DAF5 RID: 56053
		En,
		// Token: 0x0400DAF6 RID: 56054
		Ru
	}
}
