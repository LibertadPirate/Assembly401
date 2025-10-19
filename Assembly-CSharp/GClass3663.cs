using System;
using EFT.Dialogs;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02001C54 RID: 7252
public class GClass3663 : JsonConverter<GClass3651>
{
	// Token: 0x1700260C RID: 9740
	// (get) Token: 0x0600DBAD RID: 56237 RVA: 0x00209543 File Offset: 0x00207743
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600DBAE RID: 56238 RVA: 0x00583120 File Offset: 0x00581320
	public override GClass3651 ReadJson(JsonReader reader, Type objectType, GClass3651 existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		JObject jobject = serializer.Deserialize<JObject>(reader);
		JToken jtoken = jobject["type"];
		EDialogConditionType edialogConditionType;
		if (!GClass866<EDialogConditionType>.TryDeserializeValue((jtoken != null) ? jtoken.ToString() : null, out edialogConditionType))
		{
			throw new Exception("Unable to parse dialog condition type:" + edialogConditionType.ToString());
		}
		GClass3651 gclass;
		switch (edialogConditionType)
		{
		case EDialogConditionType.VariableValue:
			gclass = new GClass3662();
			break;
		case EDialogConditionType.QuestStatus:
			gclass = new GClass3659();
			break;
		case EDialogConditionType.TraderReputation:
			gclass = new GClass3661();
			break;
		case EDialogConditionType.QuestConditionStatus:
			gclass = new GClass3658();
			break;
		case EDialogConditionType.HasNewQuests:
			gclass = new GClass3656();
			break;
		case EDialogConditionType.MainLogicalGroup:
			gclass = new GClass3653();
			break;
		case EDialogConditionType.LogicalSubGroup:
			gclass = new GClass3654();
			break;
		case EDialogConditionType.HasItemForHandover:
			gclass = new GClass3655();
			break;
		case EDialogConditionType.ServiceAvailable:
			gclass = new GClass3657();
			break;
		case EDialogConditionType.CurrentTrader:
			gclass = new GClass3660();
			break;
		default:
			throw new Exception("Unknown dialog condition type:" + edialogConditionType.ToString());
		}
		GClass3651 gclass2 = gclass;
		serializer.Populate(jobject.CreateReader(), gclass2);
		return gclass2;
	}

	// Token: 0x0600DBAF RID: 56239 RVA: 0x00209546 File Offset: 0x00207746
	public override void WriteJson(JsonWriter writer, GClass3651 value, JsonSerializer serializer)
	{
		serializer.Serialize(writer, value);
	}
}
