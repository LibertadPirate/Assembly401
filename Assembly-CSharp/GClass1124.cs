using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using Unity.Collections;

// Token: 0x02000A85 RID: 2693
public class GClass1124 : IDisposable
{
	// Token: 0x17000C6F RID: 3183
	// (get) Token: 0x06005675 RID: 22133 RVA: 0x001B1F4B File Offset: 0x001B014B
	public bool HasPendingUpdates
	{
		get
		{
			return this.List_0.Count > 0 || this.List_1.Count > 0;
		}
	}

	// Token: 0x06005676 RID: 22134 RVA: 0x003DF84C File Offset: 0x003DDA4C
	public GClass1124(int initialCapacity = 0)
	{
		this.NativeList_0 = new NativeList<RoomPair.AudioPortalData>(initialCapacity, Allocator.Persistent);
		this.NativeList_1 = new NativeList<RoomPair.AudioPortalData>(initialCapacity, Allocator.Persistent);
		this.Dictionary_0 = new Dictionary<short, int>(initialCapacity);
		this.Bool_0 = true;
	}

	// Token: 0x06005677 RID: 22135 RVA: 0x003DF8AC File Offset: 0x003DDAAC
	public void AddPortal(short portalID, RoomPair.AudioPortalData data)
	{
		if (this.Dictionary_0.ContainsKey(portalID))
		{
			return;
		}
		int length = this.NativeList_0.Length;
		this.NativeList_0.Add(data);
		this.NativeList_1.Add(data);
		this.Dictionary_0[portalID] = length;
	}

	// Token: 0x06005678 RID: 22136 RVA: 0x003DF8FC File Offset: 0x003DDAFC
	public void UpdatePortalData(short portalID, RoomPair.AudioPortalData data)
	{
		GClass1124.Struct203 item = new GClass1124.Struct203
		{
			portalID = portalID,
			data = data
		};
		this.List_0.Add(item);
		this.List_1.Add(item);
	}

	// Token: 0x06005679 RID: 22137 RVA: 0x001B1F6B File Offset: 0x001B016B
	public NativeList<RoomPair.AudioPortalData> GetActiveList()
	{
		if (!this.Bool_0)
		{
			return this.NativeList_1;
		}
		return this.NativeList_0;
	}

	// Token: 0x0600567A RID: 22138 RVA: 0x003DF93C File Offset: 0x003DDB3C
	public void SwapBuffers()
	{
		NativeList<RoomPair.AudioPortalData> nativeList = this.Bool_0 ? this.NativeList_1 : this.NativeList_0;
		List<GClass1124.Struct203> list = this.Bool_0 ? this.List_1 : this.List_0;
		foreach (GClass1124.Struct203 @struct in list)
		{
			int index;
			if (this.Dictionary_0.TryGetValue(@struct.portalID, out index))
			{
				nativeList[index] = @struct.data;
			}
		}
		list.Clear();
		this.Bool_0 = !this.Bool_0;
	}

	// Token: 0x0600567B RID: 22139 RVA: 0x003DF9EC File Offset: 0x003DDBEC
	public void Clear()
	{
		if (this.NativeList_0.IsCreated)
		{
			this.NativeList_0.Clear();
		}
		if (this.NativeList_1.IsCreated)
		{
			this.NativeList_1.Clear();
		}
		this.Dictionary_0.Clear();
		this.List_0.Clear();
		this.List_1.Clear();
		this.Bool_0 = true;
	}

	// Token: 0x0600567C RID: 22140 RVA: 0x001B1F82 File Offset: 0x001B0182
	public void Dispose()
	{
		if (this.NativeList_0.IsCreated)
		{
			this.NativeList_0.Dispose();
		}
		if (this.NativeList_1.IsCreated)
		{
			this.NativeList_1.Dispose();
		}
	}

	// Token: 0x0600567D RID: 22141 RVA: 0x001B1FB4 File Offset: 0x001B01B4
	public int GetIndex(short portalID)
	{
		return this.Dictionary_0.GetValueOrDefault(portalID, -1);
	}

	// Token: 0x04004C1F RID: 19487
	[NonSerialized]
	public NativeList<RoomPair.AudioPortalData> NativeList_0;

	// Token: 0x04004C20 RID: 19488
	[NonSerialized]
	public NativeList<RoomPair.AudioPortalData> NativeList_1;

	// Token: 0x04004C21 RID: 19489
	[NonSerialized]
	public Dictionary<short, int> Dictionary_0;

	// Token: 0x04004C22 RID: 19490
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004C23 RID: 19491
	[NonSerialized]
	public List<GClass1124.Struct203> List_0 = new List<GClass1124.Struct203>();

	// Token: 0x04004C24 RID: 19492
	[NonSerialized]
	public List<GClass1124.Struct203> List_1 = new List<GClass1124.Struct203>();

	// Token: 0x02002697 RID: 9879
	public struct Struct203
	{
		// Token: 0x0400E161 RID: 57697
		public short portalID;

		// Token: 0x0400E162 RID: 57698
		public RoomPair.AudioPortalData data;
	}
}
