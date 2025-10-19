using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using Unity.Collections;

// Token: 0x02000A9A RID: 2714
public class GClass1138 : GInterface463, IDisposable
{
	// Token: 0x17000C80 RID: 3200
	// (get) Token: 0x0600571C RID: 22300 RVA: 0x001B2587 File Offset: 0x001B0787
	public bool IsDisposed
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17000C81 RID: 3201
	// (get) Token: 0x0600571D RID: 22301 RVA: 0x001B258F File Offset: 0x001B078F
	public Dictionary<short, BaseSpatialAudioPortal> PortalsByID { get; } = new Dictionary<short, BaseSpatialAudioPortal>();

	// Token: 0x17000C82 RID: 3202
	// (get) Token: 0x0600571E RID: 22302 RVA: 0x001B2597 File Offset: 0x001B0797
	public Dictionary<string, BaseSpatialAudioPortal> InteractivePortalsByID { get; } = new Dictionary<string, BaseSpatialAudioPortal>();

	// Token: 0x17000C83 RID: 3203
	// (get) Token: 0x0600571F RID: 22303 RVA: 0x001B259F File Offset: 0x001B079F
	public Dictionary<short, SpatialAudioRoom> RoomsByID { get; } = new Dictionary<short, SpatialAudioRoom>();

	// Token: 0x17000C84 RID: 3204
	// (get) Token: 0x06005720 RID: 22304 RVA: 0x001B25A7 File Offset: 0x001B07A7
	public Dictionary<uint, RoomPair> RoomPairsByID { get; } = new Dictionary<uint, RoomPair>();

	// Token: 0x17000C85 RID: 3205
	// (get) Token: 0x06005721 RID: 22305 RVA: 0x001B25AF File Offset: 0x001B07AF
	public Dictionary<short, RoomPair[]> RelevantRoomPairsByRoomID { get; } = new Dictionary<short, RoomPair[]>();

	// Token: 0x17000C86 RID: 3206
	// (get) Token: 0x06005722 RID: 22306 RVA: 0x001B25B7 File Offset: 0x001B07B7
	public int RoutesDataCount
	{
		get
		{
			return this.Dictionary_0.Count;
		}
	}

	// Token: 0x17000C87 RID: 3207
	// (get) Token: 0x06005723 RID: 22307 RVA: 0x001B25C4 File Offset: 0x001B07C4
	public NativeList<RoomPair.AudioPortalData> StaticPortalDataList
	{
		get
		{
			return this.Gclass1124_0.GetActiveList();
		}
	}

	// Token: 0x17000C88 RID: 3208
	// (get) Token: 0x06005724 RID: 22308 RVA: 0x001B25D1 File Offset: 0x001B07D1
	public bool HasPendingPortalUpdates
	{
		get
		{
			return this.Gclass1124_0.HasPendingUpdates;
		}
	}

	// Token: 0x17000C89 RID: 3209
	// (get) Token: 0x06005725 RID: 22309 RVA: 0x001B25DE File Offset: 0x001B07DE
	[TupleElementNames(new string[]
	{
		"emitterId",
		"listenerId"
	})]
	public IReadOnlyDictionary<ValueTuple<short, short>, RoomPair> RoomPairIndex
	{
		[return: TupleElementNames(new string[]
		{
			"emitterId",
			"listenerId"
		})]
		get
		{
			return this.Dictionary_3;
		}
	}

	// Token: 0x06005726 RID: 22310 RVA: 0x003E2D48 File Offset: 0x003E0F48
	public void AddStaticPortalData(BaseSpatialAudioPortal portal)
	{
		RoomPair.AudioPortalData audioPortalData = this.method_0(portal);
		this.Dictionary_1[portal.ID] = audioPortalData;
		this.Gclass1124_0.AddPortal(portal.ID, audioPortalData);
	}

	// Token: 0x06005727 RID: 22311 RVA: 0x001B25E6 File Offset: 0x001B07E6
	public bool TryGetPortalById(short id, out BaseSpatialAudioPortal portal)
	{
		return this.PortalsByID.TryGetValue(id, out portal);
	}

	// Token: 0x06005728 RID: 22312 RVA: 0x001B25F5 File Offset: 0x001B07F5
	public bool TryGetInteractivePortalById(string id, out BaseSpatialAudioPortal portal)
	{
		return this.InteractivePortalsByID.TryGetValue(id, out portal);
	}

	// Token: 0x06005729 RID: 22313 RVA: 0x003E2D84 File Offset: 0x003E0F84
	public bool TryGetRoutesData(uint roomPairID, out NativeArray<AudioRouteData> data)
	{
		GClass1138.Struct207 @struct;
		if (this.Dictionary_0.TryGetValue(roomPairID, out @struct))
		{
			data = this.NativeArray_0.GetSubArray(@struct.startIndex, @struct.Count);
			return true;
		}
		data = default(NativeArray<AudioRouteData>);
		return false;
	}

	// Token: 0x0600572A RID: 22314 RVA: 0x003E2DCC File Offset: 0x003E0FCC
	public void AddRoutesData(uint roomPairID, AudioRouteData[] data)
	{
		this.List_0.Add(new GClass1138.Struct208
		{
			roomPairID = roomPairID,
			data = data
		});
	}

	// Token: 0x0600572B RID: 22315 RVA: 0x001B2604 File Offset: 0x001B0804
	public void UpdatePortalData(short portalID, BaseSpatialAudioPortal.PortalState portalState, float closureLevel, float depth, float traversalCost)
	{
		this.method_1(portalID, closureLevel, depth, traversalCost);
	}

	// Token: 0x0600572C RID: 22316 RVA: 0x003E2E00 File Offset: 0x003E1000
	public void UpdateInitialPortalsData()
	{
		foreach (KeyValuePair<short, BaseSpatialAudioPortal> keyValuePair in this.PortalsByID)
		{
			short num;
			BaseSpatialAudioPortal baseSpatialAudioPortal;
			keyValuePair.Deconstruct(out num, out baseSpatialAudioPortal);
			short portalID = num;
			BaseSpatialAudioPortal baseSpatialAudioPortal2 = baseSpatialAudioPortal;
			this.UpdatePortalData(portalID, baseSpatialAudioPortal2.state, baseSpatialAudioPortal2.PortalClosureLevel, baseSpatialAudioPortal2.Depth, baseSpatialAudioPortal2.traversalMaxCost);
		}
		this.SwapPortalBuffers();
	}

	// Token: 0x0600572D RID: 22317 RVA: 0x003E2E84 File Offset: 0x003E1084
	public RoomPair.AudioPortalData method_0(BaseSpatialAudioPortal portal)
	{
		return new RoomPair.AudioPortalData
		{
			portalNormal = portal.transform.forward,
			portalRight = portal.transform.right,
			portalUp = portal.transform.up,
			portalHalfSize = portal.GetPortalHalfSize(),
			closureLevel = portal.PortalClosureLevel,
			traversalMaxCost = portal.traversalMaxCost,
			depth = portal.Depth,
			center = portal.portalCollider.bounds.center,
			frontRoomWallOcclusion = portal.FrontRoom.WallOcclusion,
			backRoomWallOcclusion = portal.BackRoom.WallOcclusion,
			isFrontRoomOutdoor = portal.FrontRoom.Type.IsOutdoor(),
			isBackRoomOutdoor = portal.BackRoom.Type.IsOutdoor()
		};
	}

	// Token: 0x0600572E RID: 22318 RVA: 0x003E2F84 File Offset: 0x003E1184
	public void method_1(short portalID, float closureLevel, float depth, float traversalCost)
	{
		RoomPair.AudioPortalData audioPortalData;
		if (this.Dictionary_1.TryGetValue(portalID, out audioPortalData))
		{
			audioPortalData.closureLevel = closureLevel;
			audioPortalData.depth = depth;
			audioPortalData.traversalMaxCost = traversalCost;
			this.Dictionary_1[portalID] = audioPortalData;
			this.Gclass1124_0.UpdatePortalData(portalID, audioPortalData);
			return;
		}
		BaseSpatialAudioPortal portal;
		if (this.PortalsByID.TryGetValue(portalID, out portal))
		{
			RoomPair.AudioPortalData audioPortalData2 = this.method_0(portal);
			this.Dictionary_1[portalID] = audioPortalData2;
			this.Gclass1124_0.AddPortal(portalID, audioPortalData2);
			return;
		}
		GClass722.Instance.LogError(string.Format("Can't find portal with ID : {0}", portalID), Array.Empty<object>());
	}

	// Token: 0x0600572F RID: 22319 RVA: 0x003E3028 File Offset: 0x003E1228
	public void FinalizeRoutesData()
	{
		int num = 0;
		foreach (GClass1138.Struct208 @struct in this.List_0)
		{
			num += @struct.data.Length;
		}
		this.NativeArray_0 = new NativeArray<AudioRouteData>(num, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		int num2 = 0;
		foreach (GClass1138.Struct208 struct2 in this.List_0)
		{
			for (int i = 0; i < struct2.data.Length; i++)
			{
				this.NativeArray_0[num2 + i] = struct2.data[i];
			}
			this.Dictionary_0[struct2.roomPairID] = new GClass1138.Struct207
			{
				startIndex = num2,
				endExclusive = num2 + struct2.data.Length
			};
			num2 += struct2.data.Length;
		}
		this.List_0.Clear();
	}

	// Token: 0x06005730 RID: 22320 RVA: 0x003E3158 File Offset: 0x003E1358
	public void FinalizePortalIndicesData()
	{
		int num = 0;
		foreach (RoomPair roomPair in this.RoomPairsByID.Values)
		{
			foreach (RoomPair.Route route in roomPair.Routes)
			{
				num += route.PortalIDs.Length;
			}
		}
		this.NativeArray_1 = new NativeArray<int>(num, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		int num2 = 0;
		foreach (KeyValuePair<uint, RoomPair> keyValuePair in this.RoomPairsByID)
		{
			RoomPair value = keyValuePair.Value;
			int num3 = 0;
			foreach (RoomPair.Route route2 in value.Routes)
			{
				num3 += route2.PortalIDs.Length;
			}
			this.Dictionary_2[keyValuePair.Key] = new GClass1138.Struct207
			{
				startIndex = num2,
				endExclusive = num2 + num3
			};
			RoomPair.Route[] routes = value.Routes;
			for (int i = 0; i < routes.Length; i++)
			{
				foreach (short portalID in routes[i].PortalIDs)
				{
					int index = this.Gclass1124_0.GetIndex(portalID);
					this.NativeArray_1[num2++] = index;
				}
			}
		}
	}

	// Token: 0x06005731 RID: 22321 RVA: 0x003E3300 File Offset: 0x003E1500
	public bool TryGetPortalIndicesData(uint roomPairID, out NativeArray<int> data)
	{
		GClass1138.Struct207 @struct;
		if (this.Dictionary_2.TryGetValue(roomPairID, out @struct))
		{
			data = this.NativeArray_1.GetSubArray(@struct.startIndex, @struct.Count);
			return true;
		}
		data = default(NativeArray<int>);
		return false;
	}

	// Token: 0x06005732 RID: 22322 RVA: 0x001B2612 File Offset: 0x001B0812
	public void SwapPortalBuffers()
	{
		this.Gclass1124_0.SwapBuffers();
		GlobalEventHandlerClass.CreateEvent<GClass3575>().Invoke();
	}

	// Token: 0x06005733 RID: 22323 RVA: 0x003E3348 File Offset: 0x003E1548
	public void Clear()
	{
		Dictionary<short, BaseSpatialAudioPortal> portalsByID = this.PortalsByID;
		if (portalsByID != null)
		{
			portalsByID.Clear();
		}
		Dictionary<uint, RoomPair> roomPairsByID = this.RoomPairsByID;
		if (roomPairsByID != null)
		{
			roomPairsByID.Clear();
		}
		Dictionary<short, RoomPair[]> relevantRoomPairsByRoomID = this.RelevantRoomPairsByRoomID;
		if (relevantRoomPairsByRoomID != null)
		{
			relevantRoomPairsByRoomID.Clear();
		}
		if (this.Dictionary_3 != null)
		{
			this.Dictionary_3.Clear();
			this.Dictionary_3 = null;
		}
		if (this.NativeArray_0.IsCreated)
		{
			this.NativeArray_0.Dispose();
		}
		List<GClass1138.Struct208> list_ = this.List_0;
		if (list_ != null)
		{
			list_.Clear();
		}
		Dictionary<uint, GClass1138.Struct207> dictionary_ = this.Dictionary_0;
		if (dictionary_ != null)
		{
			dictionary_.Clear();
		}
		if (this.NativeArray_1.IsCreated)
		{
			this.NativeArray_1.Dispose();
		}
		Dictionary<uint, GClass1138.Struct207> dictionary_2 = this.Dictionary_2;
		if (dictionary_2 != null)
		{
			dictionary_2.Clear();
		}
		GClass1124 gclass1124_ = this.Gclass1124_0;
		if (gclass1124_ == null)
		{
			return;
		}
		gclass1124_.Clear();
	}

	// Token: 0x06005734 RID: 22324 RVA: 0x003E3418 File Offset: 0x003E1618
	public void BuildRoomPairIndex()
	{
		this.Dictionary_3 = new Dictionary<ValueTuple<short, short>, RoomPair>();
		if (this.RelevantRoomPairsByRoomID == null)
		{
			return;
		}
		foreach (KeyValuePair<short, RoomPair[]> keyValuePair in this.RelevantRoomPairsByRoomID)
		{
			RoomPair[] value = keyValuePair.Value;
			if (value != null && value.Length != 0)
			{
				foreach (RoomPair roomPair in value)
				{
					if (roomPair == null)
					{
						GClass722.Instance.LogError(string.Format("Can't find room pair with ID {0}", keyValuePair.Key), Array.Empty<object>());
					}
					else
					{
						short firstRoomID = roomPair.FirstRoomID;
						short secondRoomID = roomPair.SecondRoomID;
						ValueTuple<short, short> key = (firstRoomID < secondRoomID) ? new ValueTuple<short, short>(firstRoomID, secondRoomID) : new ValueTuple<short, short>(secondRoomID, firstRoomID);
						this.Dictionary_3.TryAdd(key, roomPair);
					}
				}
			}
			else
			{
				GClass722.Instance.LogError(string.Format("Can't build room pair index ID: {0}", keyValuePair.Key), Array.Empty<object>());
			}
		}
	}

	// Token: 0x06005735 RID: 22325 RVA: 0x001B2629 File Offset: 0x001B0829
	public void Dispose()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		this.Clear();
		this.Gclass1124_0.Dispose();
	}

	// Token: 0x04004CC5 RID: 19653
	public LocationBakeSettings bakeSettings;

	// Token: 0x04004CC6 RID: 19654
	public uint roomPairMaxRoutesCapacity;

	// Token: 0x04004CC7 RID: 19655
	public uint roomPairMaxPortalsCapacity;

	// Token: 0x04004CC8 RID: 19656
	[NonSerialized]
	public GClass1124 Gclass1124_0 = new GClass1124(0);

	// Token: 0x04004CC9 RID: 19657
	[NonSerialized]
	public List<GClass1138.Struct208> List_0 = new List<GClass1138.Struct208>();

	// Token: 0x04004CCA RID: 19658
	[NonSerialized]
	public NativeArray<AudioRouteData> NativeArray_0;

	// Token: 0x04004CCB RID: 19659
	[NonSerialized]
	public Dictionary<uint, GClass1138.Struct207> Dictionary_0 = new Dictionary<uint, GClass1138.Struct207>();

	// Token: 0x04004CCC RID: 19660
	[NonSerialized]
	public Dictionary<short, RoomPair.AudioPortalData> Dictionary_1 = new Dictionary<short, RoomPair.AudioPortalData>();

	// Token: 0x04004CCD RID: 19661
	[NonSerialized]
	public NativeArray<int> NativeArray_1;

	// Token: 0x04004CCE RID: 19662
	[NonSerialized]
	public Dictionary<uint, GClass1138.Struct207> Dictionary_2 = new Dictionary<uint, GClass1138.Struct207>();

	// Token: 0x04004CCF RID: 19663
	[TupleElementNames(new string[]
	{
		"emitterId",
		"listenerId"
	})]
	[NonSerialized]
	public Dictionary<ValueTuple<short, short>, RoomPair> Dictionary_3 = new Dictionary<ValueTuple<short, short>, RoomPair>();

	// Token: 0x04004CD0 RID: 19664
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004CD1 RID: 19665
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<short, BaseSpatialAudioPortal> Dictionary_4;

	// Token: 0x04004CD2 RID: 19666
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<string, BaseSpatialAudioPortal> Dictionary_5;

	// Token: 0x04004CD3 RID: 19667
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<short, SpatialAudioRoom> Dictionary_6;

	// Token: 0x04004CD4 RID: 19668
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<uint, RoomPair> Dictionary_7;

	// Token: 0x04004CD5 RID: 19669
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<short, RoomPair[]> Dictionary_8;

	// Token: 0x020026A0 RID: 9888
	public struct Struct207
	{
		// Token: 0x17002E0B RID: 11787
		// (get) Token: 0x06011A17 RID: 72215 RVA: 0x00237829 File Offset: 0x00235A29
		public int Count
		{
			get
			{
				return this.endExclusive - this.startIndex;
			}
		}

		// Token: 0x0400E186 RID: 57734
		public int startIndex;

		// Token: 0x0400E187 RID: 57735
		public int endExclusive;
	}

	// Token: 0x020026A1 RID: 9889
	public struct Struct208
	{
		// Token: 0x0400E188 RID: 57736
		public uint roomPairID;

		// Token: 0x0400E189 RID: 57737
		public AudioRouteData[] data;
	}
}
