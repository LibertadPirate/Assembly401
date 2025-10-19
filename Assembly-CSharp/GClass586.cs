using System;
using System.Collections.Generic;

// Token: 0x02000476 RID: 1142
public class GClass586 : IAIDataRoomLogic
{
	// Token: 0x0600254F RID: 9551 RVA: 0x0018FBD1 File Offset: 0x0018DDD1
	public void RemoveRoom(ISpatialRoom room)
	{
		if (this.IspatialRoom_0 != null && room != null && room == this.IspatialRoom_0)
		{
			this.IspatialRoom_0 = null;
		}
	}

	// Token: 0x06002550 RID: 9552 RVA: 0x0018FBEE File Offset: 0x0018DDEE
	public void AddRoom(ISpatialRoom room)
	{
		this.IspatialRoom_0 = room;
	}

	// Token: 0x06002551 RID: 9553 RVA: 0x0018FBF7 File Offset: 0x0018DDF7
	public List<ISpatialPortal> GetPortals()
	{
		if (this.IspatialRoom_0 == null)
		{
			return null;
		}
		return this.IspatialRoom_0.GetPortals();
	}

	// Token: 0x06002552 RID: 9554 RVA: 0x0018FC0E File Offset: 0x0018DE0E
	public bool HaveRoom()
	{
		return this.IspatialRoom_0 != null;
	}

	// Token: 0x04001A69 RID: 6761
	[NonSerialized]
	public ISpatialRoom IspatialRoom_0;
}
