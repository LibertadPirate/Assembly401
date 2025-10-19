using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x0200159A RID: 5530
public class GClass2637 : JsonConverter
{
	// Token: 0x0600AEEC RID: 44780 RVA: 0x001EC68E File Offset: 0x001EA88E
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600AEED RID: 44781 RVA: 0x0050DBC0 File Offset: 0x0050BDC0
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
		{
			return null;
		}
		object obj = serializer.ContractResolver.ResolveContract(objectType).DefaultCreator();
		if (reader.TokenType == JsonToken.StartArray)
		{
			JArray.Load(reader);
			return obj;
		}
		if (reader.TokenType != JsonToken.StartObject)
		{
			reader.Read();
			return obj;
		}
		using (JsonReader jsonReader = JObject.Load(reader).CreateReader())
		{
			serializer.Populate(jsonReader, obj);
		}
		return obj;
	}

	// Token: 0x0600AEEE RID: 44782 RVA: 0x001EC695 File Offset: 0x001EA895
	public override bool CanConvert(Type objectType)
	{
		return objectType == typeof(GClass2638<>);
	}
}
