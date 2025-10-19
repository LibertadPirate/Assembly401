using System;
using System.Collections.Generic;

// Token: 0x0200047F RID: 1151
public class GClass590 : IAIDataRoomLogic
{
	// Token: 0x0600262B RID: 9771 RVA: 0x001902F1 File Offset: 0x0018E4F1
	public void AddRoom(ISpatialRoom room)
	{
	}

	// Token: 0x0600262C RID: 9772 RVA: 0x001902F3 File Offset: 0x0018E4F3
	public List<ISpatialPortal> GetPortals()
	{
		return this.List_0;
	}

	// Token: 0x0600262D RID: 9773 RVA: 0x001902FB File Offset: 0x0018E4FB
	public bool HaveRoom()
	{
		return false;
	}

	// Token: 0x0600262E RID: 9774 RVA: 0x001902FE File Offset: 0x0018E4FE
	public void RemoveRoom(ISpatialRoom room)
	{
	}

	// Token: 0x04001AB0 RID: 6832
	[NonSerialized]
	public List<ISpatialPortal> List_0 = new List<ISpatialPortal>();
}
