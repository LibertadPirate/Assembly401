using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02000FDA RID: 4058
public class GClass1863 : JsonConverter
{
	// Token: 0x06007DB3 RID: 32179 RVA: 0x001CBE7B File Offset: 0x001CA07B
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		serializer.Serialize(writer, ((GClass846)value).JToken);
	}

	// Token: 0x06007DB4 RID: 32180 RVA: 0x001CBE8F File Offset: 0x001CA08F
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		return new GClass846
		{
			JToken = serializer.Deserialize<JToken>(reader)
		};
	}

	// Token: 0x06007DB5 RID: 32181 RVA: 0x001CBEA4 File Offset: 0x001CA0A4
	public override bool CanConvert(Type objectType)
	{
		return objectType == typeof(GClass846);
	}
}
