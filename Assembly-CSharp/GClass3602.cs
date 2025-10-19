using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02001C1E RID: 7198
public class GClass3602 : JsonConverter<GClass3606>
{
	// Token: 0x1700258A RID: 9610
	// (get) Token: 0x0600DA50 RID: 55888 RVA: 0x00208824 File Offset: 0x00206A24
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600DA51 RID: 55889 RVA: 0x00208827 File Offset: 0x00206A27
	public override void WriteJson(JsonWriter writer, GClass3606 data, JsonSerializer serializer)
	{
	}

	// Token: 0x0600DA52 RID: 55890 RVA: 0x00580EFC File Offset: 0x0057F0FC
	public override GClass3606 ReadJson(JsonReader reader, Type objectType, GClass3606 existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		JObject jobject = serializer.Deserialize<JObject>(reader);
		string text = jobject.Value<string>("type");
		GClass3606.EConditionType econditionType;
		Enum.TryParse<GClass3606.EConditionType>(text, out econditionType);
		GClass3606 gclass;
		switch (econditionType)
		{
		case GClass3606.EConditionType.VariableValue:
			gclass = new GClass3607();
			break;
		case GClass3606.EConditionType.QuestStatus:
			gclass = new GClass3608();
			break;
		case GClass3606.EConditionType.QuestConditionStatus:
			gclass = new GClass3609();
			break;
		case GClass3606.EConditionType.TraderReputation:
			gclass = new GClass3610();
			break;
		case GClass3606.EConditionType.HasNewQuests:
			gclass = new GClass3613();
			break;
		case GClass3606.EConditionType.ServiceAvailable:
			gclass = new GClass3611();
			break;
		case GClass3606.EConditionType.CurrentTrader:
			gclass = new GClass3612();
			break;
		default:
			throw new ArgumentOutOfRangeException("typeName", "Unknown condition type: " + text);
		}
		GClass3606 gclass2 = gclass;
		JsonReader reader2 = jobject.CreateReader();
		serializer.Populate(reader2, gclass2);
		return gclass2;
	}
}
