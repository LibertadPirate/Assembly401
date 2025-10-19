using System;
using System.Collections.Generic;

namespace EFT.UI
{
	// Token: 0x02001D67 RID: 7527
	[Serializable]
	public class TextGameStatsData
	{
		// Token: 0x0600E674 RID: 58996 RVA: 0x00211688 File Offset: 0x0020F888
		public void AddGroup(StatGroup group)
		{
			this.statGroups.Add(group);
		}

		// Token: 0x0600E675 RID: 58997 RVA: 0x005AC7EC File Offset: 0x005AA9EC
		public static TextGameStatsData GetInitialData(TextGameStatsData sourceData, GClass3617 dialogController)
		{
			TextGameStatsData textGameStatsData = new TextGameStatsData();
			foreach (StatGroup statGroup in sourceData.statGroups)
			{
				StatGroup statGroup2 = new StatGroup(statGroup.titleKey);
				foreach (StatVariable statVariable in statGroup.variables)
				{
					if (statVariable != null)
					{
						int variableValue = dialogController.GetVariableValue(statVariable.Id);
						if (statVariable.ShowIfZeroValue || variableValue != 0)
						{
							statGroup2.AddVariable(statVariable);
						}
					}
				}
				if (statGroup2.variables.Count > 0)
				{
					textGameStatsData.AddGroup(statGroup2);
				}
			}
			return textGameStatsData;
		}

		// Token: 0x0400AE7C RID: 44668
		public List<StatGroup> statGroups = new List<StatGroup>();
	}
}
