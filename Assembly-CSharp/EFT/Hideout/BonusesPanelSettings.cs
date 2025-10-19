using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200141D RID: 5149
	public class BonusesPanelSettings : SerializedScriptableObject
	{
		// Token: 0x170018B1 RID: 6321
		public Sprite this[Enum status]
		{
			get
			{
				if (status is EBonusType)
				{
					EBonusType key = (EBonusType)status;
					return this.BonusTypeMap[key];
				}
				if (status is ESkillClass)
				{
					return this.BonusTypeMap[EBonusType.SkillGroupLevelingBoost];
				}
				if (status is ESkillId)
				{
					return this.BonusTypeMap[EBonusType.SkillLevelingBoost];
				}
				return null;
			}
		}

		// Token: 0x040085FA RID: 34298
		public Dictionary<EBonusType, Sprite> BonusTypeMap;

		// Token: 0x040085FB RID: 34299
		public Dictionary<ESkillClass, Sprite> SkillTypeMap;

		// Token: 0x040085FC RID: 34300
		public Dictionary<ESkillId, Sprite> SkillIdMap;
	}
}
