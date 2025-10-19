using System;
using System.Collections.Generic;
using EFT;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020004B9 RID: 1209
public class GClass619
{
	// Token: 0x060028EC RID: 10476 RVA: 0x00318108 File Offset: 0x00316308
	public static string DoClear(string target, string origins, string key)
	{
		string text = target;
		if (target == null)
		{
			return text;
		}
		int num = target.IndexOf(key, StringComparison.Ordinal);
		if (num < 0)
		{
			return text;
		}
		target = target.Substring(num + key.Length, target.Length - (num + key.Length));
		int num2 = origins.IndexOf(key, StringComparison.Ordinal);
		if (num2 < 0)
		{
			return text;
		}
		string data = origins.Substring(num2 + key.Length, origins.Length - (num2 + key.Length));
		string text2 = GClass619.smethod_2("{", "}", data, 2);
		if (text2 != null && text2.Length >= 5)
		{
			int num3 = 0;
			List<string> list = new List<string>();
			int i = 500;
			int startIndex = 0;
			while (i > 0)
			{
				i--;
				int startSearchIndex;
				int num4;
				string text3 = GClass619.smethod_4(startIndex, "\"", "\"", text2, out startSearchIndex, out num4);
				if (text3 != null)
				{
					if (text3.Length >= 2)
					{
						int num5;
						string text4 = GClass619.smethod_0(text2, text3, startSearchIndex, out num5);
						if (text4 != null && num5 > 0)
						{
							num5++;
							text2 = text2.Substring(num5, text2.Length - num5);
							startIndex = 0;
							int startSearchIndex2;
							if (!GClass619.FindNameInJson(target, text3, 0, out startSearchIndex2))
							{
								continue;
							}
							string text5 = GClass619.smethod_0(target, text3, startSearchIndex2, out num5);
							string value = text4.Trim();
							string text6 = text5.Trim();
							if (!text6.Equals(value) || text6.Length < 1)
							{
								continue;
							}
							int num6 = target.IndexOf(text3, StringComparison.Ordinal);
							int num7 = target.IndexOf(text6, num6, StringComparison.Ordinal);
							if (num7 <= 0)
							{
								Debug.LogError("can't find at target:" + text6 + " key:" + key);
								continue;
							}
							if (num6 <= 0)
							{
								Debug.LogError("can't find at target:" + text3 + " key:" + key);
								continue;
							}
							try
							{
								num7 += text6.Length;
								int num8 = target.IndexOf(",", num7, StringComparison.Ordinal);
								int num9 = target.IndexOf("}", num7, StringComparison.Ordinal);
								if (num9 <= 0 || num9 >= num8)
								{
									num7 = num8 + 1;
								}
								num6--;
								list.Add(target.Substring(num6, num7 - num6));
								num3++;
							}
							catch (Exception)
							{
								Debug.LogError(string.Format("can't del:{0}  startOfDel:{1}  endToDel:{2}  trimTargetValue:{3}  val{4}", new object[]
								{
									target.Length,
									num6,
									num7,
									text6.Length,
									text6
								}));
							}
							continue;
						}
					}
					else
					{
						Debug.LogError("name is too short:" + text3 + "  block:" + key);
					}
				}
				IL_285:
				foreach (string oldValue in list)
				{
					text = text.Replace(oldValue, "");
				}
				return text;
			}
			goto IL_285;
		}
		return text;
	}

	// Token: 0x060028ED RID: 10477 RVA: 0x003183F8 File Offset: 0x003165F8
	public static string smethod_0(string data, string fieldName, int startSearchIndex, out int indexofRemain)
	{
		int startIndex = startSearchIndex + fieldName.Length - 1;
		int num = data.IndexOf(":", startIndex, StringComparison.Ordinal);
		if (num < 0)
		{
			indexofRemain = -1;
			return null;
		}
		int num2 = num + 1;
		while (num2 < data.Length && char.IsWhiteSpace(data[num2]))
		{
			num2++;
		}
		if (num2 >= data.Length)
		{
			indexofRemain = -1;
			return null;
		}
		char c = data[num2];
		int num3 = -1;
		if (c == '"')
		{
			bool flag = false;
			for (int i = num2 + 1; i < data.Length; i++)
			{
				if (flag)
				{
					flag = false;
				}
				else if (data[i] == '\\')
				{
					flag = true;
				}
				else if (data[i] == '"')
				{
					num3 = i + 1;
					IL_AE:
					if (num3 < 0)
					{
						indexofRemain = -1;
						return null;
					}
					int num4 = -1;
					int j = num3;
					while (j < data.Length)
					{
						if (data[j] != ',' && data[j] != '}')
						{
							if (data[j] != ']')
							{
								if (char.IsWhiteSpace(data[j]))
								{
									j++;
									continue;
								}
								break;
							}
						}
						num4 = j;
						IL_10C:
						if (num4 < 0)
						{
							indexofRemain = -1;
							return null;
						}
						indexofRemain = num4;
						return data.Substring(num2, num3 - num2);
					}
					goto IL_10C;
				}
			}
			goto IL_AE;
		}
		if (c == '[')
		{
			int num5 = GClass619.smethod_1(data, num2, '[', ']');
			if (num5 < 0)
			{
				indexofRemain = -1;
				return null;
			}
			int num6 = -1;
			int k = num5;
			while (k < data.Length)
			{
				if (data[k] != ',' && data[k] != '}')
				{
					if (data[k] != ']')
					{
						if (char.IsWhiteSpace(data[k]))
						{
							k++;
							continue;
						}
						break;
					}
				}
				num6 = k;
				IL_199:
				if (num6 < 0)
				{
					num6 = num5;
				}
				indexofRemain = num6;
				return data.Substring(num2, num5 - num2);
			}
			goto IL_199;
		}
		else
		{
			if (c != '{')
			{
				int num7 = -1;
				int l = num2;
				while (l < data.Length)
				{
					if (data[l] != ',' && data[l] != '}')
					{
						if (data[l] != ']')
						{
							l++;
							continue;
						}
					}
					num7 = l;
					IL_282:
					if (num7 < 0)
					{
						indexofRemain = -1;
						return null;
					}
					indexofRemain = num7;
					return data.Substring(num2, num7 - num2).Trim();
				}
				goto IL_282;
			}
			int num8 = GClass619.smethod_1(data, num2, '{', '}');
			if (num8 < 0)
			{
				indexofRemain = -1;
				return null;
			}
			int num9 = -1;
			int m = num8;
			while (m < data.Length)
			{
				if (data[m] != ',' && data[m] != '}')
				{
					if (data[m] != ']')
					{
						if (char.IsWhiteSpace(data[m]))
						{
							m++;
							continue;
						}
						break;
					}
				}
				num9 = m;
				IL_225:
				if (num9 < 0)
				{
					num9 = num8;
				}
				indexofRemain = num9;
				return data.Substring(num2, num8 - num2);
			}
			goto IL_225;
		}
	}

	// Token: 0x060028EE RID: 10478 RVA: 0x003186A8 File Offset: 0x003168A8
	public static bool FindNameInJson(string jsonString, string name, int startPosition, out int foundPosition)
	{
		foundPosition = -1;
		if (!string.IsNullOrEmpty(jsonString) && !string.IsNullOrEmpty(name))
		{
			string text = "\"" + name + "\"";
			int startIndex = startPosition;
			bool flag = false;
			while (!flag)
			{
				foundPosition = jsonString.IndexOf(text, startIndex, StringComparison.Ordinal);
				if (foundPosition < 0)
				{
					return false;
				}
				bool flag2;
				if (foundPosition == 0)
				{
					flag2 = true;
				}
				else
				{
					char c = jsonString[foundPosition - 1];
					flag2 = (c == '{' || c == ',' || char.IsWhiteSpace(c));
				}
				bool flag3 = false;
				int num = foundPosition + text.Length;
				if (num < jsonString.Length)
				{
					int num2 = jsonString.IndexOf(':', num);
					if (num2 >= 0)
					{
						bool flag4 = true;
						for (int i = num; i < num2; i++)
						{
							if (!char.IsWhiteSpace(jsonString[i]))
							{
								flag4 = false;
								IL_C5:
								flag3 = flag4;
								goto IL_C9;
							}
						}
						goto IL_C5;
					}
				}
				IL_C9:
				if (flag2 && flag3)
				{
					flag = true;
				}
				else
				{
					startIndex = foundPosition + 1;
				}
			}
			try
			{
				if (jsonString.IndexOf(":", foundPosition + text.Length, StringComparison.Ordinal) < 0)
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Ошибка при поиске значения для " + name + ": " + ex.Message);
			}
			return true;
		}
		return false;
	}

	// Token: 0x060028EF RID: 10479 RVA: 0x003187EC File Offset: 0x003169EC
	public static int smethod_1(string text, int openBracketPosition, char openBracket, char closeBracket)
	{
		int num = 0;
		for (int i = openBracketPosition; i < text.Length; i++)
		{
			if (text[i] == openBracket)
			{
				num++;
			}
			else if (text[i] == closeBracket)
			{
				num--;
				if (num == 0)
				{
					return i + 1;
				}
			}
		}
		return -1;
	}

	// Token: 0x060028F0 RID: 10480 RVA: 0x00318834 File Offset: 0x00316A34
	public static string DoMerge(string from, string to, string key)
	{
		int num = from.IndexOf(key, StringComparison.Ordinal);
		if (num < 0)
		{
			return to;
		}
		from = from.Substring(num, from.Length - num);
		string text = GClass619.smethod_2("{", "}", from, 2);
		if (text == null)
		{
			return to;
		}
		int i = 500;
		while (i > 0)
		{
			i--;
			string text2 = GClass619.smethod_2("\"", "\"", text, 0);
			if (text2 == null)
			{
				break;
			}
			int num2;
			string text3 = GClass619.smethod_0(text, text2, 0, out num2);
			if (text3 == null || num2 <= 0)
			{
				break;
			}
			num2++;
			text = text.Substring(num2, text.Length - num2);
			int num3;
			if (!GClass619.FindNameInJson(to, text2, 0, out num3))
			{
				string text4 = text2 + "\":" + text3 + ",";
				int startIndex = to.IndexOf(key, StringComparison.Ordinal);
				int num4 = to.IndexOf("{", startIndex, StringComparison.Ordinal);
				to = to.Insert(num4 + 1, text4);
				Debug.Log("  can't find name:" + text2 + "  at pvp inserted:" + text4);
			}
			else
			{
				int num5;
				string text5 = GClass619.smethod_0(to.Substring(num3, to.Length - num3), text2, 0, out num5);
				if (text5 != null)
				{
					int num6 = to.IndexOf(":", num3 + text2.Length - 1, StringComparison.Ordinal);
					int num7 = to.IndexOf(text5, num3 + text2.Length - 1, StringComparison.Ordinal) + text5.Length - num6;
					to = to.Remove(num6 + 1, num7 - 1);
					int num8 = to.IndexOf(text2, StringComparison.Ordinal);
					int num9 = to.IndexOf(":", num8, StringComparison.Ordinal);
					if (num8 > 0)
					{
						to = to.Insert(num9 + 1, text3);
						Debug.LogError(string.Concat(new string[]
						{
							"chnage:",
							text2,
							"   valueToChange:",
							text5,
							" to:",
							text3
						}));
					}
				}
			}
		}
		return to;
	}

	// Token: 0x060028F1 RID: 10481 RVA: 0x00318A18 File Offset: 0x00316C18
	public static string smethod_2(string from, string to, string data, int offset = 0)
	{
		int num = data.IndexOf(from, StringComparison.Ordinal);
		if (num < 0)
		{
			return null;
		}
		int num2 = data.IndexOf(to, num + 1, StringComparison.Ordinal);
		if (num2 < 0)
		{
			return null;
		}
		return data.Substring(num + offset, num2 - (num + offset));
	}

	// Token: 0x060028F2 RID: 10482 RVA: 0x00318A54 File Offset: 0x00316C54
	public static string smethod_3(string from, string to, string data, out int open, out int close)
	{
		open = data.IndexOf(from, StringComparison.Ordinal);
		close = -1;
		if (open < 0)
		{
			return null;
		}
		close = data.IndexOf(to, open + 1, StringComparison.Ordinal);
		if (close < 0)
		{
			return null;
		}
		open++;
		return data.Substring(open, close - open);
	}

	// Token: 0x060028F3 RID: 10483 RVA: 0x00318AA4 File Offset: 0x00316CA4
	public static string smethod_4(int startIndex, string from, string to, string data, out int open, out int close)
	{
		open = data.IndexOf(from, startIndex, StringComparison.Ordinal);
		close = -1;
		if (open < 0)
		{
			return null;
		}
		close = data.IndexOf(to, open + 1, StringComparison.Ordinal);
		if (close < 0)
		{
			return null;
		}
		open++;
		return data.Substring(open, close - open);
	}

	// Token: 0x060028F4 RID: 10484 RVA: 0x00318AFC File Offset: 0x00316CFC
	public static string RemoveEmptyLines(string input, bool removeComments = true, bool removeEmptyLines = true)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		string[] array = input.Split(new string[]
		{
			"\r\n",
			"\r",
			"\n"
		}, StringSplitOptions.None);
		List<string> list = new List<string>();
		foreach (string text in array)
		{
			string text2 = text.Trim();
			if ((!removeEmptyLines || !string.IsNullOrWhiteSpace(text2)) && (!removeComments || !text2.StartsWith("//")))
			{
				list.Add(text);
			}
		}
		return string.Join(Environment.NewLine, list);
	}

	// Token: 0x060028F5 RID: 10485 RVA: 0x00318B88 File Offset: 0x00316D88
	public static string AddTrailingCommas(string jsonString)
	{
		if (string.IsNullOrEmpty(jsonString))
		{
			return jsonString;
		}
		string[] array = jsonString.Split(new string[]
		{
			"\r\n",
			"\r",
			"\n"
		}, StringSplitOptions.None);
		List<string> list = new List<string>();
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (!string.IsNullOrWhiteSpace(text) && !text.StartsWith("//"))
			{
				if (!text.EndsWith(",") && !text.EndsWith("{") && !text.EndsWith("[") && !text.EndsWith(":"))
				{
					string text2 = null;
					int j = i + 1;
					while (j < array.Length)
					{
						string text3 = array[j].Trim();
						if (string.IsNullOrWhiteSpace(text3) || text3.StartsWith("//"))
						{
							j++;
						}
						else
						{
							text2 = text3;
							IL_DD:
							if (text2 != null && (text2.StartsWith("}") || text2.StartsWith("]")) && !array[i].EndsWith(","))
							{
								array[i] += ",";
								goto IL_11C;
							}
							goto IL_11C;
						}
					}
					goto IL_DD;
				}
				IL_11C:
				list.Add(array[i]);
			}
			else
			{
				list.Add(array[i]);
			}
		}
		return string.Join(Environment.NewLine, list);
	}

	// Token: 0x060028F6 RID: 10486 RVA: 0x00318CE0 File Offset: 0x00316EE0
	public static string Clear(WildSpawnType role, BotDifficulty dif)
	{
		string text = LocalBotSettingsProviderClass.LoadDifficultyStringInternal(dif, role, false);
		if (text == null)
		{
			return null;
		}
		string text2 = LocalBotSettingsProviderClass.LoadDifficultyStringInternal(dif, role, true);
		if (text2 == null)
		{
			return null;
		}
		text2 = GClass619.AddTrailingCommas(text2);
		text = GClass619.AddTrailingCommas(text);
		text2 = GClass619.DoClear(text2, text, "Mind");
		text2 = GClass619.DoClear(text2, text, "Lay");
		text2 = GClass619.DoClear(text2, text, "Aiming");
		text2 = GClass619.DoClear(text2, text, "Look");
		text2 = GClass619.DoClear(text2, text, "Shoot");
		text2 = GClass619.DoClear(text2, text, "Move");
		text2 = GClass619.DoClear(text2, text, "Grenade");
		text2 = GClass619.DoClear(text2, text, "Cover");
		text2 = GClass619.DoClear(text2, text, "Hearing");
		text2 = GClass619.DoClear(text2, text, "Boss");
		text2 = GClass619.DoClear(text2, text, "Change");
		text2 = GClass619.DoClear(text2, text, "Scattering");
		try
		{
			text2 = GClass619.RemoveEmptyLines(text2, true, true);
			text2.ParseJsonTo(Array.Empty<JsonConverter>());
			LocalBotSettingsProviderClass.SaveDifficultyStringInternal(dif, role, true, text2);
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("ERROR Final clear :{0}", arg));
			Debug.LogError("ERROR Final clear :" + text2);
		}
		return text2;
	}
}
