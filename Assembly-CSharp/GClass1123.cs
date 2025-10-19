using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using UnityEngine;

// Token: 0x02000A84 RID: 2692
public class GClass1123 : GInterface463
{
	// Token: 0x06005667 RID: 22119 RVA: 0x003DF1FC File Offset: 0x003DD3FC
	public void FillData(List<SpatialAudioRoom> audioRooms)
	{
		foreach (SpatialAudioRoom room in audioRooms)
		{
			this.method_0(room);
		}
		this.method_3();
	}

	// Token: 0x06005668 RID: 22120 RVA: 0x001B1EA8 File Offset: 0x001B00A8
	public bool TryGetPortalsByRelativeOutdoorRoomID(int roomID, out List<BaseSpatialAudioPortal> portals)
	{
		return this.Dictionary_0.TryGetValue(roomID, out portals);
	}

	// Token: 0x06005669 RID: 22121 RVA: 0x001B1EB7 File Offset: 0x001B00B7
	public bool TryGetOutdoorPortalData(int roomID, out PortalData[] data)
	{
		return this.Dictionary_2.TryGetValue(roomID, out data);
	}

	// Token: 0x0600566A RID: 22122 RVA: 0x001B1EC6 File Offset: 0x001B00C6
	public bool TryGetIndoorRoomsIdsByOutRoomID(int roomID, out short[] ids)
	{
		return this.Dictionary_3.TryGetValue(roomID, out ids);
	}

	// Token: 0x0600566B RID: 22123 RVA: 0x003DF254 File Offset: 0x003DD454
	public bool TryUpdateConcretePortalData(int portalID)
	{
		bool result = false;
		Dictionary<int, int> dictionary;
		if (this.Dictionary_4.TryGetValue(portalID, out dictionary))
		{
			foreach (KeyValuePair<int, int> keyValuePair in dictionary)
			{
				int num;
				int num2;
				keyValuePair.Deconstruct(out num, out num2);
				int roomID = num;
				int num3 = num2;
				List<BaseSpatialAudioPortal> list;
				PortalData[] array;
				if (this.TryGetPortalsByRelativeOutdoorRoomID(roomID, out list) && this.TryGetOutdoorPortalData(roomID, out array) && array.Length > num3 && list.Count > num3)
				{
					array[num3].state = (byte)list[num3].state;
					result = true;
				}
			}
		}
		return result;
	}

	// Token: 0x0600566C RID: 22124 RVA: 0x003DF30C File Offset: 0x003DD50C
	public void FullUpdatePortalsData(int outRoomID)
	{
		List<BaseSpatialAudioPortal> list;
		if (!this.TryGetPortalsByRelativeOutdoorRoomID(outRoomID, out list))
		{
			return;
		}
		PortalData[] array;
		if (!this.TryGetOutdoorPortalData(outRoomID, out array))
		{
			return;
		}
		if (array.Length != list.Count)
		{
			Debug.LogError("portal data not identical with portals");
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			array[i].state = (byte)list[i].state;
		}
	}

	// Token: 0x0600566D RID: 22125 RVA: 0x003DF370 File Offset: 0x003DD570
	public void method_0(SpatialAudioRoom room)
	{
		if (!room.Type.IsOutdoor())
		{
			return;
		}
		int num = 0;
		short id = room.ID;
		foreach (SpatialAudioRoom.RoomConnection roomConnection in room.roomConnections)
		{
			SpatialAudioRoom connectedRoom = roomConnection.connectedRoom;
			if (connectedRoom.Type.IsOutdoor() && connectedRoom.priority < room.priority)
			{
				foreach (SpatialAudioRoom.RoomConnection roomConnection2 in connectedRoom.roomConnections)
				{
					SpatialAudioRoom connectedRoom2 = roomConnection2.connectedRoom;
					if (connectedRoom2.Type.IsOutdoor())
					{
						foreach (SpatialAudioRoom.RoomConnection connection in connectedRoom2.roomConnections)
						{
							this.method_1((int)id, connection, ref num);
						}
					}
					this.method_1((int)id, roomConnection2, ref num);
				}
			}
			this.method_1((int)id, roomConnection, ref num);
		}
	}

	// Token: 0x0600566E RID: 22126 RVA: 0x003DF4BC File Offset: 0x003DD6BC
	public void method_1(int rootRoomID, SpatialAudioRoom.RoomConnection connection, ref int portalIndex)
	{
		foreach (BaseSpatialAudioPortal baseSpatialAudioPortal in connection.connectingPortals)
		{
			if (baseSpatialAudioPortal.ToOutdoor && (!baseSpatialAudioPortal.FrontRoom.Type.IsOutdoor() || !baseSpatialAudioPortal.BackRoom.Type.IsOutdoor()) && this.method_2(rootRoomID, baseSpatialAudioPortal, portalIndex))
			{
				portalIndex++;
			}
		}
	}

	// Token: 0x0600566F RID: 22127 RVA: 0x003DF520 File Offset: 0x003DD720
	public bool method_2(int roomID, BaseSpatialAudioPortal portal, int portalIndex)
	{
		List<BaseSpatialAudioPortal> list;
		if (this.Dictionary_0.TryGetValue(roomID, out list) && list.Contains(portal))
		{
			return false;
		}
		List<BaseSpatialAudioPortal> list2;
		if (!this.Dictionary_0.TryGetValue(roomID, out list2))
		{
			this.Dictionary_0[roomID] = new List<BaseSpatialAudioPortal>
			{
				portal
			};
		}
		else
		{
			list2.Add(portal);
		}
		Dictionary<int, BaseSpatialAudioPortal> dictionary;
		if (this.Dictionary_1.TryGetValue(roomID, out dictionary))
		{
			dictionary[(int)portal.ID] = portal;
		}
		else
		{
			this.Dictionary_1[roomID] = new Dictionary<int, BaseSpatialAudioPortal>
			{
				{
					(int)portal.ID,
					portal
				}
			};
		}
		Dictionary<int, int> dictionary2;
		if (!this.Dictionary_4.TryGetValue((int)portal.ID, out dictionary2))
		{
			this.Dictionary_4[(int)portal.ID] = new Dictionary<int, int>
			{
				{
					roomID,
					portalIndex
				}
			};
		}
		else
		{
			dictionary2[roomID] = portalIndex;
		}
		return true;
	}

	// Token: 0x06005670 RID: 22128 RVA: 0x003DF5F4 File Offset: 0x003DD7F4
	public void method_3()
	{
		foreach (KeyValuePair<int, List<BaseSpatialAudioPortal>> keyValuePair in this.Dictionary_0)
		{
			int num;
			List<BaseSpatialAudioPortal> list;
			keyValuePair.Deconstruct(out num, out list);
			int num2 = num;
			List<BaseSpatialAudioPortal> list2 = list;
			int count = list2.Count;
			this.Dictionary_2[num2] = new PortalData[count];
			this.Dictionary_3[num2] = Array.Empty<short>();
			short num3 = 0;
			short num4 = 0;
			while ((int)num4 < count)
			{
				BaseSpatialAudioPortal baseSpatialAudioPortal = list2[(int)num4];
				if (!baseSpatialAudioPortal.FrontRoom.Type.IsOutdoor() || !baseSpatialAudioPortal.BackRoom.Type.IsOutdoor())
				{
					short num5;
					this.method_4(baseSpatialAudioPortal, num3, num2, out num5);
					this.Dictionary_2[num2][(int)num4] = this.method_6(baseSpatialAudioPortal, num3, num5);
					num3 += num5;
				}
				num4 += 1;
			}
		}
	}

	// Token: 0x06005671 RID: 22129 RVA: 0x003DF700 File Offset: 0x003DD900
	public void method_4(BaseSpatialAudioPortal portal, short startIndex, int outRoomID, out short indoorRoomsCount)
	{
		indoorRoomsCount = 0;
		SpatialAudioRoom spatialAudioRoom = portal.FrontRoom.Type.IsIndoor() ? portal.FrontRoom : portal.BackRoom;
		short[] array = this.Dictionary_3[outRoomID];
		indoorRoomsCount = (short)(spatialAudioRoom.roomConnections.Count + 1);
		int num = array.Length + (int)indoorRoomsCount;
		this.Dictionary_3[outRoomID] = this.method_5(outRoomID, num);
		this.Dictionary_3[outRoomID][(int)startIndex] = spatialAudioRoom.ID;
		if (indoorRoomsCount > 1)
		{
			int num2 = (int)(startIndex + 1);
			int num3 = 0;
			foreach (SpatialAudioRoom.RoomConnection roomConnection in spatialAudioRoom.roomConnections)
			{
				if (roomConnection.connectedRoom.Type.IsOutdoor())
				{
					num--;
					this.Dictionary_3[outRoomID] = this.method_5(outRoomID, num);
					indoorRoomsCount -= 1;
				}
				else
				{
					this.Dictionary_3[outRoomID][num2 + num3] = roomConnection.connectedRoom.ID;
					num3++;
				}
			}
		}
	}

	// Token: 0x06005672 RID: 22130 RVA: 0x003DF828 File Offset: 0x003DDA28
	public short[] method_5(int outRoomID, int newSize)
	{
		short[] result = this.Dictionary_3[outRoomID];
		Array.Resize<short>(ref result, newSize);
		return result;
	}

	// Token: 0x06005673 RID: 22131 RVA: 0x001B1ED5 File Offset: 0x001B00D5
	public PortalData method_6(BaseSpatialAudioPortal portal, short startIndex, short indoorRoomsCount)
	{
		return new PortalData((int)portal.ID, portal.transform.position, portal.transform.up, portal.traversalMaxCost, (byte)portal.state, portal.Depth, startIndex, indoorRoomsCount);
	}

	// Token: 0x04004C19 RID: 19481
	[NonSerialized]
	public Dictionary<int, List<BaseSpatialAudioPortal>> Dictionary_0 = new Dictionary<int, List<BaseSpatialAudioPortal>>();

	// Token: 0x04004C1A RID: 19482
	[NonSerialized]
	public Dictionary<int, Dictionary<int, BaseSpatialAudioPortal>> Dictionary_1 = new Dictionary<int, Dictionary<int, BaseSpatialAudioPortal>>();

	// Token: 0x04004C1B RID: 19483
	[NonSerialized]
	public Dictionary<int, PortalData[]> Dictionary_2 = new Dictionary<int, PortalData[]>();

	// Token: 0x04004C1C RID: 19484
	[NonSerialized]
	public Dictionary<int, short[]> Dictionary_3 = new Dictionary<int, short[]>();

	// Token: 0x04004C1D RID: 19485
	[NonSerialized]
	public HashSet<short> HashSet_0;

	// Token: 0x04004C1E RID: 19486
	[NonSerialized]
	public Dictionary<int, Dictionary<int, int>> Dictionary_4 = new Dictionary<int, Dictionary<int, int>>();
}
