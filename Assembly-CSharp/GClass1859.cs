using System;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02000FD6 RID: 4054
public class GClass1859<T> : JsonConverter<T> where T : Enum
{
	// Token: 0x06007DA5 RID: 32165 RVA: 0x001CBE05 File Offset: 0x001CA005
	public override void WriteJson(JsonWriter writer, T value, JsonSerializer serializer)
	{
		serializer.Serialize(writer, Convert.ToInt32(value));
	}

	// Token: 0x06007DA6 RID: 32166 RVA: 0x0046D9FC File Offset: 0x0046BBFC
	public override T ReadJson(JsonReader reader, Type objectType, T existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		T t = default(T);
		int? num = reader.ReadAsInt32();
		try
		{
			t = (T)((object)Enum.Parse(typeof(T), num.ToString(), true));
		}
		catch
		{
			Debug.LogError(string.Format("Failed to convert {0} into {1}. Default value \"{2}\" has been read to avoid exceptions.", num, "T", t));
		}
		return t;
	}
}
