using System;
using EFT;
using EFT.Hideout;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x0200124F RID: 4687
public class GClass2318 : JsonConverter
{
	// Token: 0x060093A0 RID: 37792 RVA: 0x001DAF16 File Offset: 0x001D9116
	public override bool CanConvert(Type objectType)
	{
		return objectType == typeof(Requirement);
	}

	// Token: 0x060093A1 RID: 37793 RVA: 0x001DAF28 File Offset: 0x001D9128
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		throw new InvalidOperationException("Use default serialization.");
	}

	// Token: 0x060093A2 RID: 37794 RVA: 0x004B83BC File Offset: 0x004B65BC
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		JObject jobject = JObject.Load(reader);
		JToken jtoken = jobject["type"];
		string text = (jtoken != null) ? jtoken.Value<string>() : null;
		ERequirementType erequirementType;
		if (!Enum.TryParse<ERequirementType>(text, out erequirementType))
		{
			throw new ArgumentException("Can't parse '" + text + "'");
		}
		Requirement requirement;
		switch (erequirementType)
		{
		case ERequirementType.Area:
		{
			JToken jtoken2 = jobject["areaType"];
			string value = (jtoken2 != null) ? jtoken2.Value<string>() : null;
			requirement = new AreaRequirement
			{
				AreaType = (EAreaType)Enum.Parse(typeof(EAreaType), value)
			};
			break;
		}
		case ERequirementType.Item:
			requirement = new ItemRequirement();
			break;
		case ERequirementType.TraderUnlock:
			requirement = new TraderUnlockRequirement();
			break;
		case ERequirementType.TraderLoyalty:
			requirement = new TraderLoyaltyRequirement();
			break;
		case ERequirementType.Skill:
			requirement = new SkillRequirement();
			break;
		case ERequirementType.Resource:
			requirement = new ResourceRequirement();
			break;
		case ERequirementType.Tool:
			requirement = new ToolRequirement();
			break;
		case ERequirementType.QuestComplete:
			requirement = new QuestRequirement();
			break;
		case ERequirementType.Health:
			requirement = new HealthRequirement();
			break;
		case ERequirementType.BodyPartBuff:
			requirement = new BodyPartBuffRequirement();
			break;
		case ERequirementType.GameVersion:
			requirement = new GameVersionRequirement();
			break;
		default:
			throw new NotSupportedException(string.Format("Type {0} is not supported!", erequirementType));
		}
		serializer.Populate(jobject.CreateReader(), requirement);
		return requirement;
	}
}
