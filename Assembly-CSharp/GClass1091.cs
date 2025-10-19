using System;
using Bsg.GameSettings;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02000A32 RID: 2610
public class GClass1091 : JsonConverter<IGameSetting>
{
	// Token: 0x0600549A RID: 21658 RVA: 0x003DAF28 File Offset: 0x003D9128
	public override void WriteJson(JsonWriter writer, IGameSetting value, JsonSerializer serializer)
	{
		object objectValue = value.ObjectValue;
		if (objectValue != null)
		{
			JToken.FromObject(objectValue, serializer).WriteTo(writer, Array.Empty<JsonConverter>());
			return;
		}
		JValue.CreateNull().WriteTo(writer, Array.Empty<JsonConverter>());
	}

	// Token: 0x0600549B RID: 21659 RVA: 0x001B08F9 File Offset: 0x001AEAF9
	public override IGameSetting ReadJson(JsonReader reader, Type objectType, IGameSetting existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (!hasExistingValue)
		{
			throw new ArgumentException("GameSettingsJsonConverter can work only with existingValue");
		}
		existingValue.ObjectValue = serializer.Deserialize(reader, existingValue.ObjectType);
		return existingValue;
	}
}
