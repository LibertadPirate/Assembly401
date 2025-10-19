using System;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001328 RID: 4904
public class GClass2393 : JsonConverter<FullScreenMode>
{
	// Token: 0x06009D80 RID: 40320 RVA: 0x004D98F0 File Offset: 0x004D7AF0
	public override void WriteJson(JsonWriter writer, FullScreenMode value, JsonSerializer serializer)
	{
		int num = value.ToInt();
		serializer.Serialize(writer, num);
	}

	// Token: 0x06009D81 RID: 40321 RVA: 0x001E090E File Offset: 0x001DEB0E
	public override FullScreenMode ReadJson(JsonReader reader, Type objectType, FullScreenMode existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return serializer.Deserialize<int>(reader).ToFullScreenMode();
	}
}
