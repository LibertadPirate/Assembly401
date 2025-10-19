using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001069 RID: 4201
public class GClass2062 : JsonConverter<MongoID>
{
	// Token: 0x170013CE RID: 5070
	// (get) Token: 0x0600840E RID: 33806 RVA: 0x001CFEA8 File Offset: 0x001CE0A8
	public override bool CanRead
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600840F RID: 33807 RVA: 0x001CFEAB File Offset: 0x001CE0AB
	public override void WriteJson(JsonWriter writer, MongoID mongoId, JsonSerializer serializer)
	{
		writer.WriteValue(mongoId.ToString());
	}

	// Token: 0x06008410 RID: 33808 RVA: 0x001CFEC0 File Offset: 0x001CE0C0
	public override MongoID ReadJson(JsonReader reader, Type objectType, MongoID existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		throw new NotImplementedException();
	}
}
