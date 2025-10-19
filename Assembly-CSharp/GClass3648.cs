using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02001C3F RID: 7231
public class GClass3648 : JsonConverter<GClass3629>
{
	// Token: 0x170025E5 RID: 9701
	// (get) Token: 0x0600DB51 RID: 56145 RVA: 0x0020917C File Offset: 0x0020737C
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600DB52 RID: 56146 RVA: 0x0020917F File Offset: 0x0020737F
	public override void WriteJson(JsonWriter writer, GClass3629 data, JsonSerializer serializer)
	{
	}

	// Token: 0x0600DB53 RID: 56147 RVA: 0x00582EB4 File Offset: 0x005810B4
	public override GClass3629 ReadJson(JsonReader reader, Type objectType, GClass3629 existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		JObject jobject = serializer.Deserialize<JObject>(reader);
		string text = jobject.Value<string>("type");
		JsonReader reader2 = jobject.CreateReader();
		GClass3629.EActionType eactionType;
		if (!GClass866<GClass3629.EActionType>.TryDeserializeValue(text, out eactionType))
		{
			throw new ArgumentOutOfRangeException("Unknown type: " + text + " for DialogAction");
		}
		GClass3629 gclass;
		switch (eactionType)
		{
		case GClass3629.EActionType.SetVariable:
			gclass = new GClass3647();
			break;
		case GClass3629.EActionType.DiaryNote:
			gclass = new GClass3634();
			break;
		case GClass3629.EActionType.SwitchDialog:
			gclass = new GClass3645();
			break;
		case GClass3629.EActionType.QuitAction:
			gclass = new GClass3643();
			break;
		case GClass3629.EActionType.TradingScreenAction:
			gclass = new GClass3646();
			break;
		case GClass3629.EActionType.QuestsScreenAction:
			gclass = new GClass3642();
			break;
		case GClass3629.EActionType.EmbedQuestDialog:
			gclass = new GClass3641();
			break;
		case GClass3629.EActionType.SelectQuest:
			gclass = new GClass3640();
			break;
		case GClass3629.EActionType.AcceptQuest:
			gclass = new GClass3633();
			break;
		case GClass3629.EActionType.HandoverItem:
			gclass = new GClass3638();
			break;
		case GClass3629.EActionType.FinishQuest:
			gclass = new GClass3635();
			break;
		case GClass3629.EActionType.PlayerReward:
			gclass = new GClass3639(null);
			break;
		case GClass3629.EActionType.SelectSubService:
			gclass = new GClass3644();
			break;
		case GClass3629.EActionType.PurchaseService:
			gclass = new GClass3631();
			break;
		default:
			throw new ArgumentOutOfRangeException("Unknown type: " + text + " for DialogAction");
		}
		serializer.Populate(reader2, gclass);
		return gclass;
	}
}
