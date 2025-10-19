using System;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02000A34 RID: 2612
public class GClass1093 : GClass1087.GInterface66
{
	// Token: 0x060054A3 RID: 21667 RVA: 0x001B0961 File Offset: 0x001AEB61
	public GClass1093([CanBeNull] JsonSerializerSettings serializerSettings)
	{
		this.JsonSerializer_0 = JsonSerializer.CreateDefault(serializerSettings);
	}

	// Token: 0x060054A4 RID: 21668 RVA: 0x003DB070 File Offset: 0x003D9270
	public T Populate<T>(JObject json, T item, out bool needReSave)
	{
		needReSave = false;
		if (json == null)
		{
			return item;
		}
		using (JsonReader jsonReader = json.CreateReader())
		{
			this.JsonSerializer_0.Populate(jsonReader, item);
		}
		return item;
	}

	// Token: 0x060054A5 RID: 21669 RVA: 0x001B0975 File Offset: 0x001AEB75
	public JObject PrepareToSave<T>(T item)
	{
		return JObject.FromObject(item);
	}

	// Token: 0x04004AB0 RID: 19120
	[NonSerialized]
	public JsonSerializer JsonSerializer_0;
}
