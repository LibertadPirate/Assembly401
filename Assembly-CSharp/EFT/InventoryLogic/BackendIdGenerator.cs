using System;
using System.Collections.Generic;

namespace EFT.InventoryLogic
{
	// Token: 0x020018B0 RID: 6320
	[Serializable]
	public class BackendIdGenerator
	{
		// Token: 0x17001F7E RID: 8062
		// (get) Token: 0x0600C5B2 RID: 50610 RVA: 0x0054D0DC File Offset: 0x0054B2DC
		public MongoID NextId
		{
			get
			{
				if (this.IdCache.Count <= this.IdIndex)
				{
					this.IdCache.Add(new MongoID(this.Profile));
				}
				MongoID result = this.IdCache[this.IdIndex];
				this.IdIndex++;
				return result;
			}
		}

		// Token: 0x0600C5B3 RID: 50611 RVA: 0x001FA954 File Offset: 0x001F8B54
		public BackendIdGenerator(Profile profile)
		{
			this.Profile = profile;
		}

		// Token: 0x0600C5B4 RID: 50612 RVA: 0x001FA96E File Offset: 0x001F8B6E
		public void RollBack()
		{
			this.IdIndex--;
		}

		// Token: 0x04009BCD RID: 39885
		[NonSerialized]
		public List<MongoID> IdCache = new List<MongoID>();

		// Token: 0x04009BCE RID: 39886
		[NonSerialized]
		public int IdIndex;

		// Token: 0x04009BCF RID: 39887
		[NonSerialized]
		public Profile Profile;
	}
}
