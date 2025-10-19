using System;
using System.Collections.Generic;

// Token: 0x0200047A RID: 1146
public interface IAIDataRoomLogic
{
	// Token: 0x060025C0 RID: 9664
	void AddRoom(ISpatialRoom room);

	// Token: 0x060025C1 RID: 9665
	void RemoveRoom(ISpatialRoom room);

	// Token: 0x060025C2 RID: 9666
	bool HaveRoom();

	// Token: 0x060025C3 RID: 9667
	List<ISpatialPortal> GetPortals();
}
