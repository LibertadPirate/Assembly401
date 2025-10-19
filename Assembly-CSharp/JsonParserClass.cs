using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x020006AD RID: 1709
public abstract class JsonParserClass
{
	// Token: 0x06003885 RID: 14469 RVA: 0x0034DE70 File Offset: 0x0034C070
	public static T ParseJsonTo<T>(this string json, params JsonConverter[] converters)
	{
		JsonConverter[] converters2 = (converters == null || converters.Length == 0) ? JsonSerializerSettingsClass.Converters : converters;
		return JsonConvert.DeserializeObject<T>(json, converters2);
	}

	// Token: 0x06003886 RID: 14470 RVA: 0x0034DE94 File Offset: 0x0034C094
	public static T ParseJsonTo<T>(this GClass846 unparsedData, params JsonConverter[] converters)
	{
		JsonConverter[] converters2 = (converters == null || converters.Length == 0) ? JsonSerializerSettingsClass.Converters : converters;
		return JsonConvert.DeserializeObject<T>(unparsedData.ToJson(Array.Empty<JsonConverter>()), converters2);
	}

	// Token: 0x06003887 RID: 14471 RVA: 0x0019C64B File Offset: 0x0019A84B
	public static object ParseJsonTo(this GClass846 unparsedData, Type type, object existingObject, params JsonConverter[] converters)
	{
		JsonConvert.PopulateObject(unparsedData.ToJson(Array.Empty<JsonConverter>()), existingObject, new JsonSerializerSettings
		{
			Converters = ((converters == null || converters.Length == 0) ? JsonSerializerSettingsClass.Converters : converters)
		});
		return existingObject;
	}

	// Token: 0x06003888 RID: 14472 RVA: 0x0019C679 File Offset: 0x0019A879
	public static string ToPrettyJson<T>(this T obj, params JsonConverter[] converters)
	{
		return JsonConvert.SerializeObject(obj, Formatting.Indented, (converters == null || converters.Length == 0) ? JsonSerializerSettingsClass.Converters : converters);
	}

	// Token: 0x06003889 RID: 14473 RVA: 0x0019C696 File Offset: 0x0019A896
	public static string ToJson<T>(this T obj, params JsonConverter[] converters)
	{
		return JsonConvert.SerializeObject(obj, (converters == null || converters.Length == 0) ? JsonSerializerSettingsClass.Converters : converters);
	}

	// Token: 0x0600388A RID: 14474 RVA: 0x0034DEC4 File Offset: 0x0034C0C4
	public static GClass846 ToUnparsedData<T>(this T obj, params JsonConverter[] converters)
	{
		JsonSerializer jsonSerializer = new JsonSerializer();
		converters = ((converters == null || converters.Length == 0) ? JsonSerializerSettingsClass.Converters : converters);
		foreach (JsonConverter item in converters)
		{
			jsonSerializer.Converters.Add(item);
		}
		return new GClass846
		{
			JToken = JToken.FromObject(obj, jsonSerializer)
		};
	}

	// Token: 0x0600388B RID: 14475 RVA: 0x0019C6B2 File Offset: 0x0019A8B2
	public static void PopulateJson<T>(this string json, T target)
	{
		JsonConvert.PopulateObject(json, target);
	}

	// Token: 0x0600388C RID: 14476 RVA: 0x0019C6C0 File Offset: 0x0019A8C0
	public static string BeautifyJson(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return json;
		}
		return JsonParserClass.smethod_0(json, Formatting.Indented);
	}

	// Token: 0x0600388D RID: 14477 RVA: 0x0019C6D3 File Offset: 0x0019A8D3
	public static string MinifyJson(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return json;
		}
		return JsonParserClass.smethod_0(json, Formatting.None);
	}

	// Token: 0x0600388E RID: 14478 RVA: 0x0034DF24 File Offset: 0x0034C124
	public static string smethod_0(string json, Formatting formatting)
	{
		string result;
		using (StringReader stringReader = new StringReader(json))
		{
			using (StringWriter stringWriter = new StringWriter())
			{
				using (JsonTextReader jsonTextReader = new JsonTextReader(stringReader))
				{
					using (JsonTextWriter jsonTextWriter = new JsonTextWriter(stringWriter))
					{
						jsonTextWriter.Formatting = formatting;
						jsonTextWriter.WriteToken(jsonTextReader);
					}
				}
				result = stringWriter.ToString();
			}
		}
		return result;
	}

	// Token: 0x0600388F RID: 14479 RVA: 0x0034DFC4 File Offset: 0x0034C1C4
	public static void LogJsonDeserializationError<T>(string jsonData)
	{
		try
		{
			JsonConvert.DeserializeObject<T>(jsonData, JsonSerializerSettingsClass.Converters);
		}
		catch (JsonSerializationException jsonEx)
		{
			string jsonData2;
			try
			{
				jsonData2 = JsonParserClass.BeautifyJson(jsonData);
			}
			catch (Exception)
			{
				jsonData2 = jsonData;
			}
			JsonParserClass.LogJsonDeserializationError(jsonEx, jsonData2, "JSON");
		}
		catch (JsonReaderException jsonEx2)
		{
			JsonParserClass.smethod_1(jsonEx2, jsonData);
		}
		catch (Exception ex)
		{
			Debug.LogError("Unexpected JSON error: " + ex.Message + "\nStack trace: " + ex.StackTrace);
		}
	}

	// Token: 0x06003890 RID: 14480 RVA: 0x0034E05C File Offset: 0x0034C25C
	public static void smethod_1(JsonReaderException jsonEx, string jsonData)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string message = jsonEx.Message;
		stringBuilder.AppendLine("JSON syntax error: " + message);
		if (!string.IsNullOrEmpty(jsonData))
		{
			int lineNumber = jsonEx.LineNumber;
			int linePosition = jsonEx.LinePosition;
			if (lineNumber > 0)
			{
				stringBuilder.AppendLine(string.Format("Error on line {0}, position {1}", lineNumber, linePosition));
				string[] array = jsonData.Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length != 0)
				{
					int num = Math.Max(0, lineNumber - 4);
					int num2 = Math.Min(array.Length - 1, lineNumber + 2);
					stringBuilder.AppendLine("Error context:");
					for (int i = num; i <= num2; i++)
					{
						string text = (i + 1).ToString().PadLeft(4);
						string text2 = (i < array.Length) ? array[i] : string.Empty;
						stringBuilder.AppendLine(text + ": " + text2);
						if (i == lineNumber - 1)
						{
							string text3 = new string(' ', text.Length + 2);
							for (int j = 0; j < Math.Min(linePosition - 1, text2.Length); j++)
							{
								text3 += ((text2[j] == '\t') ? '\t' : ' ').ToString();
							}
							text3 += "^ ERROR";
							stringBuilder.AppendLine(text3);
						}
					}
				}
				else
				{
					stringBuilder.AppendLine("Could not split JSON into lines.");
					stringBuilder.AppendLine("JSON content (truncated if too large):");
					stringBuilder.AppendLine((jsonData.Length > 1000) ? (jsonData.Substring(0, 1000) + "...") : jsonData);
				}
			}
			else
			{
				stringBuilder.AppendLine("JSON content (truncated if too large):");
				stringBuilder.AppendLine((jsonData.Length > 1000) ? (jsonData.Substring(0, 1000) + "...") : jsonData);
			}
		}
		else
		{
			stringBuilder.AppendLine("JSON data is empty.");
		}
		stringBuilder.AppendLine("Stack trace: " + jsonEx.StackTrace);
		Debug.LogError(stringBuilder.ToString());
		Debug.LogException(jsonEx);
	}

	// Token: 0x06003891 RID: 14481 RVA: 0x0034E290 File Offset: 0x0034C490
	public static void LogJsonDeserializationError(JsonSerializationException jsonEx, string jsonData = null, string prefix = "JSON")
	{
		StringBuilder stringBuilder = new StringBuilder();
		string message = jsonEx.Message;
		stringBuilder.AppendLine(prefix + " deserialization error: " + message + ".");
		if (!string.IsNullOrEmpty(jsonData))
		{
			string[] array = new string[]
			{
				"line (\\d+), position (\\d+)",
				"Line (\\d+), position (\\d+)",
				"at line (\\d+), position (\\d+)",
				"Error occurred at line (\\d+), position (\\d+)"
			};
			int num = -1;
			int num2 = -1;
			string[] array2 = array;
			int i = 0;
			while (i < array2.Length)
			{
				string pattern = array2[i];
				Match match = Regex.Match(message, pattern);
				if (!match.Success)
				{
					i++;
				}
				else
				{
					num = int.Parse(match.Groups[1].Value);
					num2 = int.Parse(match.Groups[2].Value);
					IL_BB:
					if (num == -1 && jsonEx.StackTrace != null)
					{
						Match match2 = Regex.Match(jsonEx.StackTrace, "at position (\\d+) in JSON");
						if (match2.Success)
						{
							int val = int.Parse(match2.Groups[1].Value);
							string[] array3 = jsonData.Substring(0, Math.Min(val, jsonData.Length)).Split(new char[]
							{
								'\n',
								'\r'
							}, StringSplitOptions.RemoveEmptyEntries);
							if (array3.Length != 0)
							{
								num = array3.Length;
								num2 = array3[array3.Length - 1].Length + 1;
							}
						}
					}
					if (num != -1)
					{
						stringBuilder.AppendLine(string.Format("Error on line {0}, position {1}", num, num2));
						string[] array4 = jsonData.Split(new char[]
						{
							'\n',
							'\r'
						}, StringSplitOptions.RemoveEmptyEntries);
						int num3 = (array4.Length > 100) ? 2 : 5;
						int num4 = Math.Max(0, num - num3);
						int num5 = Math.Min(array4.Length - 1, num + num3);
						stringBuilder.AppendLine("Error context:");
						for (int j = num4; j <= num5; j++)
						{
							if (j >= array4.Length)
							{
								break;
							}
							string text = (j + 1).ToString().PadLeft(4);
							string text2 = array4[j];
							stringBuilder.AppendLine(text + ": " + text2);
							if (j == num - 1)
							{
								string text3 = new string(' ', text.Length + 2);
								int num6 = Math.Min(num2 - 1, text2.Length);
								for (int k = 0; k < num6; k++)
								{
									text3 += ((text2[k] == '\t') ? '\t' : ' ').ToString();
								}
								text3 += "^ ERROR";
								stringBuilder.AppendLine(text3);
							}
						}
						goto IL_380;
					}
					stringBuilder.AppendLine("Unable to determine exact error location. JSON preview:");
					if (jsonData.Length > 2000)
					{
						stringBuilder.AppendLine("Start of JSON:");
						stringBuilder.AppendLine(jsonData.Substring(0, 1000));
						stringBuilder.AppendLine("...");
						stringBuilder.AppendLine("End of JSON:");
						stringBuilder.AppendLine(jsonData.Substring(jsonData.Length - 1000));
					}
					else
					{
						string[] array5 = jsonData.Split(new char[]
						{
							'\n',
							'\r'
						}, StringSplitOptions.RemoveEmptyEntries);
						int num7 = Math.Min(array5.Length, 50);
						for (int l = 0; l < num7; l++)
						{
							stringBuilder.AppendLine(string.Format("{0}: {1}", l + 1, array5[l]));
						}
						if (array5.Length > num7)
						{
							stringBuilder.AppendLine(string.Format("... {0} more lines ...", array5.Length - num7));
						}
					}
					JsonParserClass.smethod_2(jsonData, stringBuilder);
					goto IL_380;
				}
			}
			goto IL_BB;
		}
		stringBuilder.AppendLine("JSON data is empty or not provided.");
		IL_380:
		stringBuilder.AppendLine("Stack trace: " + jsonEx.StackTrace);
		Debug.LogError(stringBuilder.ToString());
		Debug.LogException(jsonEx);
	}

	// Token: 0x06003892 RID: 14482 RVA: 0x0034E648 File Offset: 0x0034C848
	public static void smethod_2(string jsonData, StringBuilder errorLog)
	{
		if (string.IsNullOrEmpty(jsonData))
		{
			return;
		}
		errorLog.AppendLine("\nPossible error causes:");
		int num = jsonData.Count(new Func<char, bool>(JsonParserClass.Class462.class462_0.method_0));
		int num2 = jsonData.Count(new Func<char, bool>(JsonParserClass.Class462.class462_0.method_1));
		if (num != num2)
		{
			errorLog.AppendLine(string.Format("- Unbalanced curly braces: {0} opening vs {1} closing", num, num2));
		}
		int num3 = jsonData.Count(new Func<char, bool>(JsonParserClass.Class462.class462_0.method_2));
		int num4 = jsonData.Count(new Func<char, bool>(JsonParserClass.Class462.class462_0.method_3));
		if (num3 != num4)
		{
			errorLog.AppendLine(string.Format("- Unbalanced square brackets: {0} opening vs {1} closing", num3, num4));
		}
		int num5 = jsonData.Count(new Func<char, bool>(JsonParserClass.Class462.class462_0.method_4));
		if (num5 % 2 != 0)
		{
			errorLog.AppendLine(string.Format("- Odd number of quotes: {0} (should be even)", num5));
		}
		if (jsonData.Contains(",]") || jsonData.Contains(",}"))
		{
			errorLog.AppendLine("- Trailing comma before closing bracket or brace");
		}
		if (Regex.IsMatch(jsonData, "\"[^\"]*\":\\s*(?![\\{\\}\\[\\]\"0-9null])"))
		{
			errorLog.AppendLine("- Possible invalid value type (not object, array, string, number or null)");
		}
	}

	// Token: 0x02002413 RID: 9235
	[CompilerGenerated]
	[Serializable]
	public class Class462
	{
		// Token: 0x06011321 RID: 70433 RVA: 0x00232D8E File Offset: 0x00230F8E
		public bool method_0(char c)
		{
			return c == '{';
		}

		// Token: 0x06011322 RID: 70434 RVA: 0x00232D95 File Offset: 0x00230F95
		public bool method_1(char c)
		{
			return c == '}';
		}

		// Token: 0x06011323 RID: 70435 RVA: 0x00232D9C File Offset: 0x00230F9C
		public bool method_2(char c)
		{
			return c == '[';
		}

		// Token: 0x06011324 RID: 70436 RVA: 0x00232DA3 File Offset: 0x00230FA3
		public bool method_3(char c)
		{
			return c == ']';
		}

		// Token: 0x06011325 RID: 70437 RVA: 0x00232DAA File Offset: 0x00230FAA
		public bool method_4(char c)
		{
			return c == '"';
		}

		// Token: 0x0400D662 RID: 54882
		public static readonly JsonParserClass.Class462 class462_0 = new JsonParserClass.Class462();

		// Token: 0x0400D663 RID: 54883
		public static Func<char, bool> func_0;

		// Token: 0x0400D664 RID: 54884
		public static Func<char, bool> func_1;

		// Token: 0x0400D665 RID: 54885
		public static Func<char, bool> func_2;

		// Token: 0x0400D666 RID: 54886
		public static Func<char, bool> func_3;

		// Token: 0x0400D667 RID: 54887
		public static Func<char, bool> func_4;
	}
}
