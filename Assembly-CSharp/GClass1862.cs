using System;
using System.Collections;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02000FD9 RID: 4057
public class GClass1862 : JsonConverter
{
	// Token: 0x06007DAF RID: 32175 RVA: 0x001CBE61 File Offset: 0x001CA061
	public override bool CanConvert(Type objectType)
	{
		return typeof(IDictionary).IsAssignableFrom(objectType);
	}

	// Token: 0x06007DB0 RID: 32176 RVA: 0x0046DB3C File Offset: 0x0046BD3C
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		IDictionary dictionary = (IDictionary)value;
		JObject jobject = new JObject();
		foreach (object obj in dictionary.Keys)
		{
			object obj2 = dictionary[obj];
			jobject.Add(obj.ToString(), (obj2 == null) ? null : JToken.FromObject(obj2, serializer));
		}
		jobject.WriteTo(writer, JsonSerializerSettingsClass.Converters);
	}

	// Token: 0x06007DB1 RID: 32177 RVA: 0x0046DBCC File Offset: 0x0046BDCC
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
		{
			return null;
		}
		IDictionary dictionary = (IDictionary)serializer.ContractResolver.ResolveContract(objectType).DefaultCreator();
		if (reader.TokenType == JsonToken.StartArray)
		{
			JArray.Load(reader);
			return dictionary;
		}
		if (reader.TokenType != JsonToken.StartObject)
		{
			reader.Read();
			return dictionary;
		}
		using (JsonReader jsonReader = JObject.Load(reader).CreateReader())
		{
			serializer.Populate(jsonReader, dictionary);
		}
		return dictionary;
	}
}
