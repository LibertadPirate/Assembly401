using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02000FD8 RID: 4056
public class GClass1861<T, U> : JsonConverter where U : ISerializer<T>, new()
{
	// Token: 0x06007DAB RID: 32171 RVA: 0x0046DAD0 File Offset: 0x0046BCD0
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		U u = Activator.CreateInstance<U>();
		serializer.Serialize(writer, u.Serialize((T)((object)value)));
	}

	// Token: 0x06007DAC RID: 32172 RVA: 0x0046DB00 File Offset: 0x0046BD00
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		U u = serializer.Deserialize<U>(reader);
		return (u != null) ? u.Deserialize() : default(T);
	}

	// Token: 0x06007DAD RID: 32173 RVA: 0x001CBE47 File Offset: 0x001CA047
	public override bool CanConvert(Type objectType)
	{
		return objectType == typeof(T);
	}
}
