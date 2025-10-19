using System;

namespace EFT.UI
{
	// Token: 0x02001D6B RID: 7531
	[Serializable]
	public class BooleanStatVariable : StatVariable
	{
		// Token: 0x0600E682 RID: 59010 RVA: 0x00211744 File Offset: 0x0020F944
		public BooleanStatVariable(MongoID id, string nameKey, bool showIfZeroValue = false) : base(id, nameKey, showIfZeroValue)
		{
		}

		// Token: 0x170027C9 RID: 10185
		// (get) Token: 0x0600E683 RID: 59011 RVA: 0x0021174F File Offset: 0x0020F94F
		public override ETextGameVariableType Type
		{
			get
			{
				return ETextGameVariableType.Boolean;
			}
		}

		// Token: 0x0600E684 RID: 59012 RVA: 0x00211752 File Offset: 0x0020F952
		public override string GetDisplayText(int currentValue)
		{
			return base.GetDisplayName().Localized(null);
		}
	}
}
