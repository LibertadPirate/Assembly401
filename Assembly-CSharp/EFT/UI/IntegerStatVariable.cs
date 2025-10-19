using System;

namespace EFT.UI
{
	// Token: 0x02001D6C RID: 7532
	[Serializable]
	public class IntegerStatVariable : StatVariable
	{
		// Token: 0x0600E685 RID: 59013 RVA: 0x00211760 File Offset: 0x0020F960
		public IntegerStatVariable(MongoID id, string nameKey, bool showIfZeroValue = false) : base(id, nameKey, showIfZeroValue)
		{
		}

		// Token: 0x170027CA RID: 10186
		// (get) Token: 0x0600E686 RID: 59014 RVA: 0x0021176B File Offset: 0x0020F96B
		public override ETextGameVariableType Type
		{
			get
			{
				return ETextGameVariableType.Integer;
			}
		}

		// Token: 0x0600E687 RID: 59015 RVA: 0x005AC988 File Offset: 0x005AAB88
		public override string GetDisplayText(int currentValue)
		{
			string arg = string.Empty;
			if (!this.NameKey.IsNullOrEmpty())
			{
				arg = base.GetDisplayName().Localized(null) + ": ";
			}
			return string.Format("{0}{1}", arg, currentValue);
		}
	}
}
