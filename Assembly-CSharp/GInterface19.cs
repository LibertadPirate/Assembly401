using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EFT;

// Token: 0x02000531 RID: 1329
public interface GInterface19
{
	// Token: 0x17000775 RID: 1909
	// (get) Token: 0x06002BA4 RID: 11172
	bool Destroyed { get; }

	// Token: 0x06002BA5 RID: 11173
	Task<GClass1408> GetTemplates(GClass1408 returnInCaseOfCache);

	// Token: 0x06002BA6 RID: 11174
	void AddNotificationToHandle(string notificationType, Action<string> action);

	// Token: 0x06002BA7 RID: 11175
	Task<Dictionary<MongoID, GClass3672>> GetAllCustomizations();
}
