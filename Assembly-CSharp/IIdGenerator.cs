using System;
using EFT;

// Token: 0x02001A71 RID: 6769
public interface IIdGenerator
{
	// Token: 0x17002313 RID: 8979
	// (get) Token: 0x0600CE3A RID: 52794
	MongoID NextId { get; }

	// Token: 0x0600CE3B RID: 52795
	void RollBack();
}
