using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Audio.SpatialSystem;

// Token: 0x02000A76 RID: 2678
public class GClass1119
{
	// Token: 0x17000C67 RID: 3175
	// (get) Token: 0x0600560B RID: 22027 RVA: 0x001B1966 File Offset: 0x001AFB66
	public bool Boolean_0
	{
		get
		{
			return this.Int_0 % 300 == 0;
		}
	}

	// Token: 0x0600560C RID: 22028 RVA: 0x001B1977 File Offset: 0x001AFB77
	public IEnumerator ReadAndWriteToDataContainerCoroutine(string pathToLoad, GClass1138 container, CancellationToken cancellationToken, Action onDone = null, Action<Exception> onError = null)
	{
		GClass1119.Class782 @class = new GClass1119.Class782(0);
		@class.gclass1119_0 = this;
		@class.pathToLoad = pathToLoad;
		@class.container = container;
		@class.cancellationToken = cancellationToken;
		@class.onDone = onDone;
		return @class;
	}

	// Token: 0x0600560D RID: 22029 RVA: 0x001B19A3 File Offset: 0x001AFBA3
	public IEnumerator method_0(BinaryReader reader, GClass1138 container, CancellationToken cancellationToken)
	{
		this.Int_0 = 0;
		if (container != null && !container.IsDisposed && !cancellationToken.IsCancellationRequested)
		{
			int num = reader.ReadInt32();
			int num2;
			for (int i = 0; i < num; i = num2 + 1)
			{
				if (cancellationToken.IsCancellationRequested || container.IsDisposed)
				{
					yield break;
				}
				uint key = reader.ReadUInt32();
				RoomPair roomPair = new RoomPair();
				roomPair.Read(reader);
				container.RoomPairsByID[key] = roomPair;
				this.Int_0++;
				if (this.Boolean_0)
				{
					yield return null;
				}
				num2 = i;
			}
			yield break;
		}
		yield break;
	}

	// Token: 0x0600560E RID: 22030 RVA: 0x001B19C7 File Offset: 0x001AFBC7
	public IEnumerator method_1(BinaryReader reader, GClass1138 container, CancellationToken cancellationToken, HashSet<uint> missingRoomPairIds)
	{
		this.Int_0 = 0;
		if (container != null && !container.IsDisposed && !cancellationToken.IsCancellationRequested)
		{
			int num = reader.ReadInt32();
			int num4;
			for (int i = 0; i < num; i = num4 + 1)
			{
				if (container.IsDisposed || cancellationToken.IsCancellationRequested)
				{
					yield break;
				}
				short key = reader.ReadInt16();
				int num2 = reader.ReadInt32();
				container.RelevantRoomPairsByRoomID[key] = new RoomPair[num2];
				for (int j = 0; j < num2; j = num4 + 1)
				{
					if (container.IsDisposed || cancellationToken.IsCancellationRequested)
					{
						yield break;
					}
					uint num3 = reader.ReadUInt32();
					RoomPair roomPair;
					if (container.RoomPairsByID.TryGetValue(num3, out roomPair))
					{
						container.RelevantRoomPairsByRoomID[key][j] = roomPair;
					}
					else
					{
						missingRoomPairIds.Add(num3);
						container.RelevantRoomPairsByRoomID[key][j] = new RoomPair();
					}
					this.Int_0++;
					if (this.Boolean_0)
					{
						yield return null;
					}
					num4 = j;
				}
				num4 = i;
			}
			yield break;
		}
		yield break;
	}

	// Token: 0x0600560F RID: 22031 RVA: 0x001B19F3 File Offset: 0x001AFBF3
	public IEnumerator method_2(BinaryReader reader, GClass1138 container, CancellationToken cancellationToken)
	{
		this.Int_0 = 0;
		if (container != null && !container.IsDisposed && !cancellationToken.IsCancellationRequested)
		{
			int num = reader.ReadInt32();
			int num2;
			for (int i = 0; i < num; i = num2 + 1)
			{
				if (container.IsDisposed || cancellationToken.IsCancellationRequested)
				{
					yield break;
				}
				uint roomPairID = reader.ReadUInt32();
				AudioRouteData[] data = this.method_3(reader);
				if (container.IsDisposed || cancellationToken.IsCancellationRequested)
				{
					yield break;
				}
				container.AddRoutesData(roomPairID, data);
				this.Int_0++;
				if (this.Boolean_0)
				{
					yield return null;
				}
				num2 = i;
			}
			yield break;
		}
		yield break;
	}

	// Token: 0x06005610 RID: 22032 RVA: 0x003DDF54 File Offset: 0x003DC154
	public AudioRouteData[] method_3(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		AudioRouteData[] array = new AudioRouteData[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = default(AudioRouteData);
			array[i].Read(reader);
		}
		return array;
	}

	// Token: 0x04004BBC RID: 19388
	[NonSerialized]
	public const short Short_0 = 300;

	// Token: 0x04004BBD RID: 19389
	[NonSerialized]
	public int Int_0;
}
