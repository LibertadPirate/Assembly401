using System;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02000FD7 RID: 4055
public class GClass1860<T> : JsonConverter<T> where T : Enum
{
	// Token: 0x06007DA8 RID: 32168 RVA: 0x001CBE26 File Offset: 0x001CA026
	public override void WriteJson(JsonWriter writer, T value, JsonSerializer serializer)
	{
		serializer.Serialize(writer, Convert.ToInt32(value));
	}

	// Token: 0x06007DA9 RID: 32169 RVA: 0x0046DA74 File Offset: 0x0046BC74
	public override T ReadJson(JsonReader reader, Type objectType, T existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		T t = default(T);
		try
		{
			t = (T)((object)((int)((long)reader.Value)));
		}
		catch
		{
			Debug.LogError(string.Format("Failed to convert into {0}. Default value \"{1}\" has been read to avoid exceptions.", "T", t));
		}
		return t;
	}
}
