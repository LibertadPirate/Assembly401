using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using EFT;
using EFT.DataProviding;
using EFT.EnvironmentEffect;
using UnityEngine;

// Token: 0x02000A7E RID: 2686
public class GClass1122
{
	// Token: 0x17000C6C RID: 3180
	// (get) Token: 0x0600564B RID: 22091 RVA: 0x001B1D68 File Offset: 0x001AFF68
	public ISpatialAudioRoom ListenerCurrentRoom
	{
		get
		{
			if (this.List_3.Count > 0)
			{
				return this.List_3[0];
			}
			if (this.List_4.Count > 0)
			{
				return this.List_4[0];
			}
			return this.IspatialAudioRoom_0;
		}
	}

	// Token: 0x17000C6D RID: 3181
	// (get) Token: 0x0600564C RID: 22092 RVA: 0x001B1DA6 File Offset: 0x001AFFA6
	public int ListenerCurrentRoomID
	{
		get
		{
			if (this.ListenerCurrentRoom != null)
			{
				return (int)this.ListenerCurrentRoom.ID;
			}
			return -1;
		}
	}

	// Token: 0x17000C6E RID: 3182
	// (get) Token: 0x0600564D RID: 22093 RVA: 0x001B1DBD File Offset: 0x001AFFBD
	public int ListenerCurrentOutdoorRoomID
	{
		get
		{
			if (this.List_4.Count <= 0)
			{
				return -1;
			}
			return (int)this.List_4[0].ID;
		}
	}

	// Token: 0x0600564E RID: 22094 RVA: 0x003DE554 File Offset: 0x003DC754
	public GClass1122()
	{
		this.method_0();
		this.method_1();
	}

	// Token: 0x0600564F RID: 22095 RVA: 0x003DE604 File Offset: 0x003DC804
	public void method_0()
	{
		foreach (SpatialAudioCrossSceneGroup spatialAudioCrossSceneGroup in SpatialAudioCrossSceneGroup.AllCrossGroups)
		{
			this.method_11(spatialAudioCrossSceneGroup.AudioRooms);
		}
		this.List_1.Clear();
		foreach (SpatialAudioRoom spatialAudioRoom in this.List_0)
		{
			if (spatialAudioRoom.Type.IsOutdoor())
			{
				this.List_1.Add(spatialAudioRoom);
			}
		}
		this.method_12();
		GClass3670.CreateData<GClass1123>(EDataLifeTime.Raid);
		GClass3670.GetData<GClass1123>().FillData(this.List_0);
	}

	// Token: 0x06005650 RID: 22096 RVA: 0x003DE6DC File Offset: 0x003DC8DC
	public void method_1()
	{
		if (this.List_0.Count == 0)
		{
			return;
		}
		Bounds bounds = this.List_0[0].Bounds;
		foreach (SpatialAudioRoom spatialAudioRoom in this.List_0)
		{
			bounds.Encapsulate(spatialAudioRoom.Bounds);
		}
		this.Gclass1159_0 = new GClass1159<ISpatialAudioRoom>(bounds, 4, 6);
		foreach (SpatialAudioRoom spatialAudioRoom2 in this.List_0)
		{
			this.Gclass1159_0.Insert(spatialAudioRoom2, spatialAudioRoom2.Bounds);
		}
	}

	// Token: 0x06005651 RID: 22097 RVA: 0x003DE7B4 File Offset: 0x003DC9B4
	public void AddPlayerCurrentRoom(SpatialAudioRoom room, IPlayer player)
	{
		if (player.IsYourPlayer)
		{
			this.method_2(room);
			return;
		}
		if (player.AIData != null)
		{
			player.AIData.roomLogicLogic.AddRoom(room);
		}
		Dictionary<int, List<ISpatialAudioRoom>> dictionary = room.IsOutdoor ? this.Dictionary_2 : this.Dictionary_1;
		int id = player.Id;
		this.Dictionary_3[id] = room;
		List<ISpatialAudioRoom> list;
		if (dictionary.TryGetValue(id, out list))
		{
			list.Remove(room);
			list.Insert(0, room);
			return;
		}
		dictionary.Add(id, new List<ISpatialAudioRoom>
		{
			room
		});
	}

	// Token: 0x06005652 RID: 22098 RVA: 0x003DE844 File Offset: 0x003DCA44
	public void method_2(SpatialAudioRoom room)
	{
		if (this.ListenerCurrentRoom.IsValid && this.ListenerCurrentRoom.ID == room.ID)
		{
			return;
		}
		List<ISpatialAudioRoom> list = room.IsOutdoor ? this.List_4 : this.List_3;
		if (list.Contains(room))
		{
			list.Remove(room);
			list.Insert(0, room);
		}
		else
		{
			list.Insert(0, room);
		}
		ISpatialAudioRoom listenerCurrentRoom = this.ListenerCurrentRoom;
		this.EaudioRoomTypeMask_0 = ((listenerCurrentRoom != null) ? listenerCurrentRoom.Type : EAudioRoomTypeMask.Outdoor);
		GlobalEventHandlerClass.CreateEvent<GClass3573>().Invoke(this.ListenerCurrentRoom, this.ListenerCurrentRoomID, this.EaudioRoomTypeMask_0, this.ListenerCurrentOutdoorRoomID, EPlayerRoomInteractionState.Enter);
	}

	// Token: 0x06005653 RID: 22099 RVA: 0x003DE8E8 File Offset: 0x003DCAE8
	public void RemovePlayerCurrentRoom(SpatialAudioRoom room, IPlayer player)
	{
		try
		{
			IAIData aidata = player.AIData;
			if (aidata != null)
			{
				aidata.roomLogicLogic.RemoveRoom(room);
			}
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("RemovePlayerCurrentRoom:{0}", arg));
		}
		if (player.IsYourPlayer)
		{
			this.method_3(room);
			return;
		}
		Dictionary<int, List<ISpatialAudioRoom>> dictionary = room.IsOutdoor ? this.Dictionary_2 : this.Dictionary_1;
		int id = player.Id;
		List<ISpatialAudioRoom> list;
		if (dictionary.TryGetValue(id, out list))
		{
			if (list.Count == 1)
			{
				this.Dictionary_3[id] = room;
			}
			list.Remove(room);
		}
	}

	// Token: 0x06005654 RID: 22100 RVA: 0x003DE988 File Offset: 0x003DCB88
	public void method_3(SpatialAudioRoom room)
	{
		(room.IsOutdoor ? this.List_4 : this.List_3).Remove(room);
		this.EaudioRoomTypeMask_0 = ((this.ListenerCurrentRoom == null) ? EAudioRoomTypeMask.Outdoor : this.ListenerCurrentRoom.Type);
		GlobalEventHandlerClass.CreateEvent<GClass3573>().Invoke(this.ListenerCurrentRoom, this.ListenerCurrentRoomID, this.EaudioRoomTypeMask_0, this.ListenerCurrentOutdoorRoomID, EPlayerRoomInteractionState.Exit);
	}

	// Token: 0x06005655 RID: 22101 RVA: 0x003DE9F4 File Offset: 0x003DCBF4
	public ISpatialAudioRoom GetOtherPlayerCurrentRoom(int playerId)
	{
		ISpatialAudioRoom ispatialAudioRoom_ = this.IspatialAudioRoom_0;
		List<ISpatialAudioRoom> list;
		if (this.Dictionary_1.TryGetValue(playerId, out list) && list.Count > 0)
		{
			return list[0];
		}
		List<ISpatialAudioRoom> list2;
		if (this.Dictionary_2.TryGetValue(playerId, out list2) && list2.Count > 0)
		{
			return list2[0];
		}
		return ispatialAudioRoom_;
	}

	// Token: 0x06005656 RID: 22102 RVA: 0x003DEA50 File Offset: 0x003DCC50
	public ISpatialAudioRoom method_4<T>(List<T> roomsToCheck, Vector3 position) where T : class, ISpatialAudioRoom
	{
		this.List_2.Clear();
		foreach (T t in roomsToCheck)
		{
			if (this.method_6(t, position))
			{
				this.List_2.Add(t);
			}
			if (this.List_2.Count >= 5)
			{
				break;
			}
		}
		return this.method_9(this.List_2, this.List_2.Count);
	}

	// Token: 0x06005657 RID: 22103 RVA: 0x003DEAEC File Offset: 0x003DCCEC
	public ISpatialAudioRoom method_5(List<SpatialAudioRoom.RoomConnection> connectionsToCheck, Vector3 position)
	{
		this.List_2.Clear();
		foreach (SpatialAudioRoom.RoomConnection roomConnection in connectionsToCheck)
		{
			if (this.method_6(roomConnection.connectedRoom, position))
			{
				this.List_2.Add(roomConnection.connectedRoom);
			}
			if (this.List_2.Count >= 5)
			{
				break;
			}
		}
		return this.method_9(this.List_2, this.List_2.Count);
	}

	// Token: 0x06005658 RID: 22104 RVA: 0x003DEB88 File Offset: 0x003DCD88
	public bool method_6(ISpatialAudioRoom room, Vector3 position)
	{
		if (!room.Bounds.Contains(position))
		{
			return false;
		}
		BoxCollider[] colliders = room.Colliders;
		for (int i = 0; i < colliders.Length; i++)
		{
			if (colliders[i].bounds.Contains(position))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005659 RID: 22105 RVA: 0x003DEBD4 File Offset: 0x003DCDD4
	public ISpatialAudioRoom FindInitialRoomOptimized(Vector3 position)
	{
		if (this.Gclass1159_0 != null)
		{
			this.List_5.Clear();
			this.Gclass1159_0.Query(position, this.List_5);
			this.List_2.Clear();
			foreach (ISpatialAudioRoom spatialAudioRoom in this.List_5)
			{
				if (this.method_6(spatialAudioRoom, position))
				{
					this.List_2.Add(spatialAudioRoom);
				}
			}
			if (this.List_2.Count > 0)
			{
				ISpatialAudioRoom spatialAudioRoom2 = this.List_2[0];
				for (int i = 1; i < this.List_2.Count; i++)
				{
					if (this.List_2[i].RoomSize < spatialAudioRoom2.RoomSize)
					{
						spatialAudioRoom2 = this.List_2[i];
					}
				}
				return spatialAudioRoom2;
			}
		}
		this.List_2.Clear();
		if (this.List_1.Count == 0)
		{
			return this.method_4<SpatialAudioRoom>(this.List_0, position);
		}
		foreach (SpatialAudioRoom spatialAudioRoom3 in this.List_1)
		{
			if (this.method_6(spatialAudioRoom3, position))
			{
				ISpatialAudioRoom spatialAudioRoom4 = this.method_5(spatialAudioRoom3.roomConnections, position);
				if (spatialAudioRoom4.IsValid)
				{
					this.List_2.Clear();
					this.List_2.Add(spatialAudioRoom4);
					this.List_2.Add(spatialAudioRoom3);
					break;
				}
			}
		}
		if (!this.method_7(position))
		{
			return this.method_4<SpatialAudioRoom>(this.List_0, position);
		}
		ISpatialAudioRoom spatialAudioRoom5 = this.method_9(this.List_2, this.List_2.Count);
		if (!spatialAudioRoom5.IsValid)
		{
			return this.method_4<SpatialAudioRoom>(this.List_0, position);
		}
		return spatialAudioRoom5;
	}

	// Token: 0x0600565A RID: 22106 RVA: 0x001B1DE0 File Offset: 0x001AFFE0
	public bool method_7(Vector3 sourcePos)
	{
		return this.List_2.Count != 1 || !this.List_2[0].Type.IsOutdoor() || EnvironmentManager.Instance.GetEnvironmentByPos(sourcePos) == EnvironmentType.Outdoor;
	}

	// Token: 0x0600565B RID: 22107 RVA: 0x003DEDC0 File Offset: 0x003DCFC0
	public ISpatialAudioRoom FindActualCurrentRoom(ISpatialAudioRoom previouslyKnownRoom, Vector3 currentPosition)
	{
		Bounds sourceBounds = new Bounds(currentPosition, Vector3.zero);
		return this.FindActualCurrentRoom(previouslyKnownRoom, sourceBounds);
	}

	// Token: 0x0600565C RID: 22108 RVA: 0x003DEDE4 File Offset: 0x003DCFE4
	public ISpatialAudioRoom FindActualCurrentRoom(ISpatialAudioRoom previouslyKnownRoom, Bounds sourceBounds)
	{
		List<ISpatialAudioRoom> list;
		if (previouslyKnownRoom.IsValid && this.Dictionary_0.TryGetValue(previouslyKnownRoom, out list) && list.Count > 0)
		{
			using (List<ISpatialAudioRoom>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ISpatialAudioRoom spatialAudioRoom = enumerator.Current;
					if (this.method_8(spatialAudioRoom, sourceBounds))
					{
						return spatialAudioRoom;
					}
				}
				goto IL_5C;
			}
			ISpatialAudioRoom result;
			return result;
		}
		IL_5C:
		this.List_5.Clear();
		this.Gclass1159_0.Query(sourceBounds, this.List_5);
		this.List_2.Clear();
		foreach (ISpatialAudioRoom spatialAudioRoom2 in this.List_5)
		{
			if (this.method_8(spatialAudioRoom2, sourceBounds))
			{
				this.List_2.Add(spatialAudioRoom2);
			}
		}
		if (this.List_2.Count > 0)
		{
			ISpatialAudioRoom spatialAudioRoom3 = this.List_2[0];
			for (int i = 1; i < this.List_2.Count; i++)
			{
				if (this.List_2[i].RoomSize < spatialAudioRoom3.RoomSize)
				{
					spatialAudioRoom3 = this.List_2[i];
				}
			}
			return spatialAudioRoom3;
		}
		return this.FindInitialRoomOptimized(sourceBounds.center);
	}

	// Token: 0x0600565D RID: 22109 RVA: 0x003DEF4C File Offset: 0x003DD14C
	public bool method_8(ISpatialAudioRoom room, Bounds sourceBounds)
	{
		Bounds bounds = room.Bounds;
		bounds.Expand(0.1f);
		if (!bounds.Intersects(sourceBounds))
		{
			return false;
		}
		BoxCollider[] colliders = room.Colliders;
		for (int i = 0; i < colliders.Length; i++)
		{
			Bounds bounds2 = colliders[i].bounds;
			bounds2.Expand(0.1f);
			if (bounds2.Intersects(sourceBounds))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600565E RID: 22110 RVA: 0x001B1E18 File Offset: 0x001B0018
	public ISpatialAudioRoom method_9(IReadOnlyList<ISpatialAudioRoom> proposedRooms, int roomsCount)
	{
		if (proposedRooms.Count == 0)
		{
			return this.IspatialAudioRoom_0;
		}
		if (roomsCount == 1)
		{
			return proposedRooms[0];
		}
		return this.method_10(proposedRooms[roomsCount - 1], this.method_9(proposedRooms, roomsCount - 1));
	}

	// Token: 0x0600565F RID: 22111 RVA: 0x001B1E4E File Offset: 0x001B004E
	public ISpatialAudioRoom method_10(ISpatialAudioRoom roomA, ISpatialAudioRoom roomB)
	{
		if (roomA.RoomSize >= roomB.RoomSize)
		{
			return roomB;
		}
		return roomA;
	}

	// Token: 0x06005660 RID: 22112 RVA: 0x003DEFB0 File Offset: 0x003DD1B0
	public bool TryGetMatchingRoomPair(ISpatialAudioRoom emitterRoom, ISpatialAudioRoom listenerRoom, out RoomPair roomPair, out bool isReversed)
	{
		roomPair = null;
		isReversed = false;
		if (!emitterRoom.IsValid || !listenerRoom.IsValid)
		{
			return false;
		}
		short id = emitterRoom.ID;
		short id2 = listenerRoom.ID;
		ValueTuple<short, short> key = (id < id2) ? new ValueTuple<short, short>(id, id2) : new ValueTuple<short, short>(id2, id);
		GClass1138 gclass;
		if (GClass3670.TryGetData<GClass1138>(out gclass) && gclass.RoomPairIndex.TryGetValue(key, out roomPair))
		{
			isReversed = (emitterRoom.ID > listenerRoom.ID);
			return true;
		}
		return false;
	}

	// Token: 0x06005661 RID: 22113 RVA: 0x003DF028 File Offset: 0x003DD228
	public void method_11(List<SpatialAudioRoom> audioRooms)
	{
		foreach (SpatialAudioRoom spatialAudioRoom in audioRooms)
		{
			if (spatialAudioRoom != null)
			{
				spatialAudioRoom.Initialize();
				if (spatialAudioRoom.IsInitialized && !this.List_0.Contains(spatialAudioRoom))
				{
					this.List_0.Add(spatialAudioRoom);
				}
			}
		}
	}

	// Token: 0x06005662 RID: 22114 RVA: 0x003DF09C File Offset: 0x003DD29C
	public void method_12()
	{
		if (this.List_0.Count == 0)
		{
			return;
		}
		foreach (SpatialAudioRoom room in this.List_0)
		{
			this.method_13(room);
		}
	}

	// Token: 0x06005663 RID: 22115 RVA: 0x003DF100 File Offset: 0x003DD300
	public void method_13(SpatialAudioRoom room)
	{
		List<ISpatialAudioRoom> list = GClass1122.smethod_0(room);
		if (list != null && list.Count > 0)
		{
			this.Dictionary_0[room] = list;
		}
	}

	// Token: 0x06005664 RID: 22116 RVA: 0x003DF130 File Offset: 0x003DD330
	public static List<ISpatialAudioRoom> smethod_0(SpatialAudioRoom startingRoom)
	{
		if (startingRoom == null)
		{
			return null;
		}
		List<ISpatialAudioRoom> list = new List<ISpatialAudioRoom>
		{
			startingRoom
		};
		foreach (SpatialAudioRoom.RoomConnection roomConnection in startingRoom.roomConnections)
		{
			list.Add(roomConnection.connectedRoom);
			foreach (SpatialAudioRoom.RoomConnection roomConnection2 in roomConnection.connectedRoom.roomConnections)
			{
				if (!list.Contains(roomConnection2.connectedRoom))
				{
					list.Add(roomConnection2.connectedRoom);
				}
			}
		}
		return list;
	}

	// Token: 0x06005665 RID: 22117 RVA: 0x001B1E61 File Offset: 0x001B0061
	public void Clear()
	{
		Dictionary<int, ISpatialAudioRoom> dictionary_ = this.Dictionary_3;
		if (dictionary_ != null)
		{
			dictionary_.Clear();
		}
		List<SpatialAudioRoom> list_ = this.List_0;
		if (list_ != null)
		{
			list_.Clear();
		}
		Dictionary<ISpatialAudioRoom, List<ISpatialAudioRoom>> dictionary_2 = this.Dictionary_0;
		if (dictionary_2 == null)
		{
			return;
		}
		dictionary_2.Clear();
	}

	// Token: 0x04004BE7 RID: 19431
	[NonSerialized]
	public const short Short_0 = 5;

	// Token: 0x04004BE8 RID: 19432
	[NonSerialized]
	public const float Float_0 = 0.1f;

	// Token: 0x04004BE9 RID: 19433
	[NonSerialized]
	public List<SpatialAudioRoom> List_0 = new List<SpatialAudioRoom>();

	// Token: 0x04004BEA RID: 19434
	[NonSerialized]
	public List<SpatialAudioRoom> List_1 = new List<SpatialAudioRoom>();

	// Token: 0x04004BEB RID: 19435
	[NonSerialized]
	public Dictionary<ISpatialAudioRoom, List<ISpatialAudioRoom>> Dictionary_0 = new Dictionary<ISpatialAudioRoom, List<ISpatialAudioRoom>>();

	// Token: 0x04004BEC RID: 19436
	[NonSerialized]
	public List<ISpatialAudioRoom> List_2 = new List<ISpatialAudioRoom>();

	// Token: 0x04004BED RID: 19437
	[NonSerialized]
	public List<ISpatialAudioRoom> List_3 = new List<ISpatialAudioRoom>(20);

	// Token: 0x04004BEE RID: 19438
	[NonSerialized]
	public List<ISpatialAudioRoom> List_4 = new List<ISpatialAudioRoom>(20);

	// Token: 0x04004BEF RID: 19439
	[NonSerialized]
	public Dictionary<int, List<ISpatialAudioRoom>> Dictionary_1 = new Dictionary<int, List<ISpatialAudioRoom>>();

	// Token: 0x04004BF0 RID: 19440
	[NonSerialized]
	public Dictionary<int, List<ISpatialAudioRoom>> Dictionary_2 = new Dictionary<int, List<ISpatialAudioRoom>>();

	// Token: 0x04004BF1 RID: 19441
	[NonSerialized]
	public Dictionary<int, ISpatialAudioRoom> Dictionary_3 = new Dictionary<int, ISpatialAudioRoom>();

	// Token: 0x04004BF2 RID: 19442
	[NonSerialized]
	public ISpatialAudioRoom IspatialAudioRoom_0 = new GClass1149();

	// Token: 0x04004BF3 RID: 19443
	[NonSerialized]
	public EAudioRoomTypeMask EaudioRoomTypeMask_0 = EAudioRoomTypeMask.Outdoor;

	// Token: 0x04004BF4 RID: 19444
	[NonSerialized]
	public GClass1159<ISpatialAudioRoom> Gclass1159_0;

	// Token: 0x04004BF5 RID: 19445
	[NonSerialized]
	public List<ISpatialAudioRoom> List_5 = new List<ISpatialAudioRoom>();

	// Token: 0x04004BF6 RID: 19446
	[TupleElementNames(new string[]
	{
		"emitterId",
		"listenerId"
	})]
	[NonSerialized]
	public Dictionary<ValueTuple<int, int>, RoomPair> Dictionary_4 = new Dictionary<ValueTuple<int, int>, RoomPair>();
}
