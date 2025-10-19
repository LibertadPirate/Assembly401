using System;
using System.Collections.Generic;

// Token: 0x02000297 RID: 663
public interface ISpatialRoom
{
	// Token: 0x17000430 RID: 1072
	// (get) Token: 0x06001208 RID: 4616
	short ID { get; }

	// Token: 0x06001209 RID: 4617
	List<ISpatialPortal> GetPortals();
}
