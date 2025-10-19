using System;
using System.Collections.Generic;
using EFT;
using EFT.Quests;
using UnityEngine;

// Token: 0x020011E9 RID: 4585
public class GClass2272
{
	// Token: 0x06008FF7 RID: 36855 RVA: 0x004ACED0 File Offset: 0x004AB0D0
	public bool method_0(BackendConfigSettingsClass.ServiceData service, AbstractQuestControllerClass questControllerServer, Dictionary<MongoID, Profile.TraderInfo> traderInfos)
	{
		foreach (KeyValuePair<string, float> keyValuePair in service.TraderServiceRequirements.Standings)
		{
			string text;
			float num;
			keyValuePair.Deconstruct(out text, out num);
			string text2 = text;
			float num2 = num;
			Profile.TraderInfo traderInfo;
			if (!traderInfos.TryGetValue(text2, out traderInfo))
			{
				Debug.LogError("Can't find trader with id: " + text2);
				return false;
			}
			if (traderInfo.Standing < (double)num2)
			{
				return false;
			}
		}
		foreach (string id in service.TraderServiceRequirements.CompletedQuests)
		{
			QuestClass conditional = questControllerServer.Quests.GetConditional(id);
			if (conditional == null)
			{
				return false;
			}
			if (conditional.QuestStatus != EQuestStatus.Success)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06008FF8 RID: 36856 RVA: 0x001D85E5 File Offset: 0x001D67E5
	public IEnumerable<BackendConfigSettingsClass.ServiceData> GetEligibleServices(MongoID traderId, AbstractQuestControllerClass questControllerServer, Dictionary<MongoID, Profile.TraderInfo> traderInfos)
	{
		GClass2272.Class1446 @class = new GClass2272.Class1446(-2);
		@class.gclass2272_0 = this;
		@class.mongoID_1 = traderId;
		@class.AbstractQuestControllerClass_1 = questControllerServer;
		@class.dictionary_1 = traderInfos;
		return @class;
	}
}
