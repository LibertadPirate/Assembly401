using System;
using System.Buffers;
using System.Diagnostics;
using System.Threading;
using EFT.Network;

// Token: 0x02001896 RID: 6294
public class GClass3087
{
	// Token: 0x17001F68 RID: 8040
	// (get) Token: 0x0600C519 RID: 50457 RVA: 0x001FA22E File Offset: 0x001F842E
	public int Index
	{
		get
		{
			return this.Gclass3086_0.Index;
		}
	}

	// Token: 0x0600C51A RID: 50458 RVA: 0x0054B738 File Offset: 0x00549938
	public GClass3087(GClass3070 configuration, int index, int port)
	{
		this.Gclass3086_0 = new GClass3086(configuration, index, port);
		this.Thread_0 = new Thread(new ThreadStart(this.method_0));
		this.Thread_0.Name = "NetworkHostThread";
		this.Thread_0.Priority = ThreadPriority.Highest;
		this.Thread_0.Start();
	}

	// Token: 0x0600C51B RID: 50459 RVA: 0x0054B7D0 File Offset: 0x005499D0
	public void method_0()
	{
		Stopwatch stopwatch = new Stopwatch();
		for (;;)
		{
			stopwatch.Reset();
			stopwatch.Start();
			try
			{
				this.Gclass3086_0.EarlyUpdate(0.5f);
				GClass3087.Struct887 @struct;
				byte b;
				while (this.Gclass3095_0.TryDequeue(out @struct))
				{
					this.Gclass3086_0.Connect(@struct.Connection, @struct.Address, @struct.Port, out b);
				}
				int connection;
				GClass3089 gclass;
				while (this.Gclass3086_0.Receive(out connection, out gclass, out b))
				{
					byte[] array = ArrayPool<byte>.Shared.Rent(gclass.Buffer.Count);
					Array.Copy(gclass.Buffer.Array, array, gclass.Buffer.Count);
					this.Gclass3095_2.Enqueue(new GClass3087.Struct889
					{
						Connection = connection,
						systemMessageType = gclass.Type,
						Channel = gclass.Channel,
						Buffer = new ArraySegment<byte>(array, 0, gclass.Buffer.Count)
					});
					gclass.Dispose();
				}
				GClass3087.Struct890 struct2;
				while (this.Gclass3095_3.TryDequeue(out struct2))
				{
					this.Gclass3086_0.Send(struct2.Connection, GClass3090.Get(struct2.Channel, NetworkSystemMessageType.Data, struct2.Buffer), out b);
					ArrayPool<byte>.Shared.Return(struct2.Buffer.Array, false);
				}
				GClass3087.Struct888 struct3;
				while (this.Gclass3095_1.TryDequeue(out struct3))
				{
					this.Gclass3086_0.Disconnect(struct3.Connection, out b);
				}
				this.Gclass3086_0.LateUpdate();
				goto IL_1EE;
			}
			catch (Exception arg)
			{
				this.Logger.LogError(string.Format("Error in thread process: {0}", arg), Array.Empty<object>());
				goto IL_1EE;
			}
			goto IL_1A5;
			IL_1D4:
			Thread.Sleep(Math.Max(10 - (int)stopwatch.ElapsedMilliseconds, 1));
			continue;
			IL_1A5:
			this.Logger.LogError(string.Format("Thread processing exceeded the limit [{0}/{1}]", stopwatch.ElapsedMilliseconds, 2000), Array.Empty<object>());
			goto IL_1D4;
			IL_1EE:
			stopwatch.Stop();
			if (stopwatch.ElapsedMilliseconds > 2000L)
			{
				goto IL_1A5;
			}
			goto IL_1D4;
		}
	}

	// Token: 0x0600C51C RID: 50460 RVA: 0x0054BA00 File Offset: 0x00549C00
	public int Connect(string address, int port)
	{
		int nextConnectionIndex = this.Gclass3086_0.NextConnectionIndex;
		this.Gclass3095_0.Enqueue(new GClass3087.Struct887
		{
			Connection = nextConnectionIndex,
			Address = address,
			Port = port
		});
		return nextConnectionIndex;
	}

	// Token: 0x0600C51D RID: 50461 RVA: 0x0054BA48 File Offset: 0x00549C48
	public bool Disconnect(int index)
	{
		this.Gclass3095_1.Enqueue(new GClass3087.Struct888
		{
			Connection = index
		});
		return true;
	}

	// Token: 0x0600C51E RID: 50462 RVA: 0x001FA23B File Offset: 0x001F843B
	public void GetConnectionInfo(int index, out string address, out int port, out byte error)
	{
		this.Gclass3086_0.GetConnectionInfo(index, out address, out port, out error);
	}

	// Token: 0x0600C51F RID: 50463 RVA: 0x001FA24D File Offset: 0x001F844D
	public int GetRtt(int index, out byte error)
	{
		return this.Gclass3086_0.GetRtt(index, out error);
	}

	// Token: 0x0600C520 RID: 50464 RVA: 0x001FA25C File Offset: 0x001F845C
	public int GetLossPercent(int index, out byte error)
	{
		return this.Gclass3086_0.GetLossPercent(index, out error);
	}

	// Token: 0x0600C521 RID: 50465 RVA: 0x001FA26B File Offset: 0x001F846B
	public int GetLossCount(int index, out byte error)
	{
		return this.Gclass3086_0.GetLossCount(index, out error);
	}

	// Token: 0x0600C522 RID: 50466 RVA: 0x0054BA74 File Offset: 0x00549C74
	public bool Send(int connection, NetworkChannel channel, byte[] buffer, int bufferSize)
	{
		byte[] array = ArrayPool<byte>.Shared.Rent(bufferSize);
		Array.Copy(buffer, array, bufferSize);
		this.Gclass3095_3.Enqueue(new GClass3087.Struct890
		{
			Connection = connection,
			Channel = channel,
			Buffer = new ArraySegment<byte>(array, 0, bufferSize)
		});
		return true;
	}

	// Token: 0x0600C523 RID: 50467 RVA: 0x0054BACC File Offset: 0x00549CCC
	public bool Receive(out int index, out NetworkChannel channel, out NetworkSystemMessageType systemMessageType, ref byte[] buffer, out int bufferSize)
	{
		GClass3087.Struct889 @struct;
		if (this.Gclass3095_2.TryDequeue(out @struct))
		{
			index = @struct.Connection;
			systemMessageType = @struct.systemMessageType;
			channel = @struct.Channel;
			GClass3069.EnsureCapacity(ref buffer, @struct.Buffer.Count);
			Array.Copy(@struct.Buffer.Array, @struct.Buffer.Offset, buffer, 0, @struct.Buffer.Count);
			bufferSize = @struct.Buffer.Count;
			ArrayPool<byte>.Shared.Return(@struct.Buffer.Array, false);
			return true;
		}
		index = 0;
		systemMessageType = NetworkSystemMessageType.None;
		channel = NetworkChannel.None;
		bufferSize = 0;
		return false;
	}

	// Token: 0x0600C524 RID: 50468 RVA: 0x001FA27A File Offset: 0x001F847A
	public void Shutdown()
	{
		this.Thread_0.Abort();
		this.Gclass3086_0.Shutdown();
	}

	// Token: 0x0600C525 RID: 50469 RVA: 0x001FA292 File Offset: 0x001F8492
	public GStruct420 GetStatistics(int index)
	{
		return this.Gclass3086_0.GetStatistics(index);
	}

	// Token: 0x0600C526 RID: 50470 RVA: 0x001FA2A0 File Offset: 0x001F84A0
	public GStruct418 GetDisconnectionInformation(int index)
	{
		return this.Gclass3086_0.GetDisconnectionInformation(index);
	}

	// Token: 0x04009B61 RID: 39777
	[NonSerialized]
	public const int Int_0 = 10;

	// Token: 0x04009B62 RID: 39778
	[NonSerialized]
	public const int Int_1 = 2000;

	// Token: 0x04009B63 RID: 39779
	[NonSerialized]
	public GClass3086 Gclass3086_0;

	// Token: 0x04009B64 RID: 39780
	[NonSerialized]
	public Thread Thread_0;

	// Token: 0x04009B65 RID: 39781
	[NonSerialized]
	public GClass3095<GClass3087.Struct887> Gclass3095_0 = new GClass3095<GClass3087.Struct887>();

	// Token: 0x04009B66 RID: 39782
	[NonSerialized]
	public GClass3095<GClass3087.Struct888> Gclass3095_1 = new GClass3095<GClass3087.Struct888>();

	// Token: 0x04009B67 RID: 39783
	[NonSerialized]
	public GClass3095<GClass3087.Struct889> Gclass3095_2 = new GClass3095<GClass3087.Struct889>();

	// Token: 0x04009B68 RID: 39784
	[NonSerialized]
	public GClass3095<GClass3087.Struct890> Gclass3095_3 = new GClass3095<GClass3087.Struct890>();

	// Token: 0x04009B69 RID: 39785
	public GClass727 Logger = new GClass727();

	// Token: 0x020030C5 RID: 12485
	public struct Struct887
	{
		// Token: 0x040108ED RID: 67821
		public int Connection;

		// Token: 0x040108EE RID: 67822
		public string Address;

		// Token: 0x040108EF RID: 67823
		public int Port;
	}

	// Token: 0x020030C6 RID: 12486
	public struct Struct888
	{
		// Token: 0x040108F0 RID: 67824
		public int Connection;
	}

	// Token: 0x020030C7 RID: 12487
	public struct Struct889
	{
		// Token: 0x040108F1 RID: 67825
		public int Connection;

		// Token: 0x040108F2 RID: 67826
		public NetworkSystemMessageType systemMessageType;

		// Token: 0x040108F3 RID: 67827
		public NetworkChannel Channel;

		// Token: 0x040108F4 RID: 67828
		public ArraySegment<byte> Buffer;
	}

	// Token: 0x020030C8 RID: 12488
	public struct Struct890
	{
		// Token: 0x040108F5 RID: 67829
		public int Connection;

		// Token: 0x040108F6 RID: 67830
		public NetworkChannel Channel;

		// Token: 0x040108F7 RID: 67831
		public ArraySegment<byte> Buffer;
	}
}
