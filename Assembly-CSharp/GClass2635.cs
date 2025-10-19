using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02001597 RID: 5527
public class GClass2635 : JsonConverter<GInterface276>
{
	// Token: 0x0600AEE0 RID: 44768 RVA: 0x0050DB2C File Offset: 0x0050BD2C
	public override GInterface276 ReadJson(JsonReader reader, Type objectType, GInterface276 existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		GInterface276 ginterface = (GInterface276)Activator.CreateInstance(objectType);
		JArray jToken = serializer.Deserialize<JArray>(reader);
		ginterface.Deserialize(jToken);
		return ginterface;
	}

	// Token: 0x17001AC6 RID: 6854
	// (get) Token: 0x0600AEE1 RID: 44769 RVA: 0x001EC62C File Offset: 0x001EA82C
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600AEE2 RID: 44770 RVA: 0x001EC62F File Offset: 0x001EA82F
	public override void WriteJson(JsonWriter writer, GInterface276 value, JsonSerializer serializer)
	{
	}
}
