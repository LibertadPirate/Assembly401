using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000509 RID: 1289
public class ServerSpatialController : MonoBehaviourSingleton<ServerSpatialController>
{
	// Token: 0x17000744 RID: 1860
	// (get) Token: 0x06002AAB RID: 10923 RVA: 0x001930D7 File Offset: 0x001912D7
	// (set) Token: 0x06002AAC RID: 10924 RVA: 0x001930DF File Offset: 0x001912DF
	public bool Restored { get; set; }

	// Token: 0x06002AAD RID: 10925 RVA: 0x003216A8 File Offset: 0x0031F8A8
	public void Restore()
	{
		Dictionary<int, BaseSpatialRoom> dictionary = new Dictionary<int, BaseSpatialRoom>();
		foreach (BaseSpatialRoom baseSpatialRoom in this.Rooms)
		{
			dictionary.Add((int)baseSpatialRoom.ID, baseSpatialRoom);
			baseSpatialRoom.Init();
		}
		foreach (ServerSpatialPortal serverSpatialPortal in this.Portals)
		{
			foreach (int key in serverSpatialPortal.ConnectedRoomsId)
			{
				dictionary[key].AddPortal(serverSpatialPortal);
			}
		}
		this.Restored = true;
	}

	// Token: 0x06002AAE RID: 10926 RVA: 0x001930E8 File Offset: 0x001912E8
	public void ClearInfo()
	{
		this.Restored = false;
		this.Rooms = new List<BaseSpatialRoom>();
		this.Portals = new List<ServerSpatialPortal>();
	}

	// Token: 0x04002202 RID: 8706
	public List<BaseSpatialRoom> Rooms;

	// Token: 0x04002203 RID: 8707
	public List<ServerSpatialPortal> Portals;

	// Token: 0x04002204 RID: 8708
	[CompilerGenerated]
	private bool bool_0;
}
