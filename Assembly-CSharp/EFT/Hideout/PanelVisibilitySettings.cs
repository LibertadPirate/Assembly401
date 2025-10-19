using System;
using System.Collections.Generic;

namespace EFT.Hideout
{
	// Token: 0x02001415 RID: 5141
	[Serializable]
	public class PanelVisibilitySettings
	{
		// Token: 0x0600A532 RID: 42290 RVA: 0x001E5AE7 File Offset: 0x001E3CE7
		public EPanelType method_0()
		{
			return (EPanelType)this.CurrentLevel.Count;
		}

		// Token: 0x0600A533 RID: 42291 RVA: 0x001E5AF4 File Offset: 0x001E3CF4
		public EPanelType method_1()
		{
			return (EPanelType)this.NextLevel.Count;
		}

		// Token: 0x040085BA RID: 34234
		public List<EPanelType> CurrentLevel;

		// Token: 0x040085BB RID: 34235
		public List<EPanelType> NextLevel;
	}
}
