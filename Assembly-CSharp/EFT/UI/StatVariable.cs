using System;

namespace EFT.UI
{
	// Token: 0x02001D69 RID: 7529
	[Serializable]
	public abstract class StatVariable
	{
		// Token: 0x0600E679 RID: 59001 RVA: 0x002116D1 File Offset: 0x0020F8D1
		public StatVariable(MongoID id, string nameKey, bool showIfZeroValue = false)
		{
			this.Id = id;
			this.NameKey = nameKey;
			this.ShowIfZeroValue = showIfZeroValue;
		}

		// Token: 0x170027C7 RID: 10183
		// (get) Token: 0x0600E67A RID: 59002
		public abstract ETextGameVariableType Type { get; }

		// Token: 0x0600E67B RID: 59003
		public abstract string GetDisplayText(int currentValue);

		// Token: 0x0600E67C RID: 59004 RVA: 0x002116EE File Offset: 0x0020F8EE
		public string GetDisplayName()
		{
			if (string.IsNullOrEmpty(this.NameKey))
			{
				return this.Id;
			}
			return this.NameKey;
		}

		// Token: 0x0400AE7F RID: 44671
		public readonly MongoID Id;

		// Token: 0x0400AE80 RID: 44672
		public readonly string NameKey;

		// Token: 0x0400AE81 RID: 44673
		public readonly bool ShowIfZeroValue;
	}
}
