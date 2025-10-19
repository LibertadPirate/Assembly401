using System;
using System.Collections.Generic;

namespace EFT.UI
{
	// Token: 0x02001D68 RID: 7528
	[Serializable]
	public class StatGroup
	{
		// Token: 0x0600E677 RID: 58999 RVA: 0x002116A9 File Offset: 0x0020F8A9
		public StatGroup(string titleKey)
		{
			this.titleKey = titleKey;
			this.variables = new List<StatVariable>();
		}

		// Token: 0x0600E678 RID: 59000 RVA: 0x002116C3 File Offset: 0x0020F8C3
		public void AddVariable(StatVariable variable)
		{
			this.variables.Add(variable);
		}

		// Token: 0x0400AE7D RID: 44669
		public string titleKey;

		// Token: 0x0400AE7E RID: 44670
		public List<StatVariable> variables;
	}
}
