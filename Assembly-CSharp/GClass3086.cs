using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using EFT.Network;
using EFT.Network.Transport;

// Token: 0x02001895 RID: 6293
public class GClass3086
{
	// Token: 0x17001F65 RID: 8037
	// (get) Token: 0x0600C501 RID: 50433 RVA: 0x0054B19C File Offset: 0x0054939C
	public int NextConnectionIndex
	{
		get
		{
			int int_ = this.Int_0;
			this.Int_0 = int_ + 1;
			return int_;
		}
	}

	// Token: 0x17001F66 RID: 8038
	// (get) Token: 0x0600C502 RID: 50434 RVA: 0x001FA196 File Offset: 0x001F8396
	public int Index { get; }

	// Token: 0x0600C503 RID: 50435 RVA: 0x0054B1BC File Offset: 0x005493BC
	public GClass3086(GClass3070 configuration, int index, int port)
	{
		this.Gclass3070_0 = configuration;
		this.Index = index;
		this.Gclass3092_0 = new GClass3092(port);
		this.Gclass3083_0 = new GClass3083(IPAddress.Any, port);
		this.Byte_0 = new byte[this.Gclass3070_0.PacketSize];
	}

	// Token: 0x17001F67 RID: 8039
	// (get) Token: 0x0600C504 RID: 50436 RVA: 0x001FA19E File Offset: 0x001F839E
	public bool Boolean_0
	{
		get
		{
			return this.Dictionary_0.Count >= this.Gclass3070_0.ConnectionLimit;
		}
	}

	// Token: 0x0600C505 RID: 50437 RVA: 0x001FA1BB File Offset: 0x001F83BB
	public bool method_0(int key, out GClass3085 connection, out byte error)
	{
		return this.method_2(this.Dictionary_0, key, out connection, out error);
	}

	// Token: 0x0600C506 RID: 50438 RVA: 0x0054B254 File Offset: 0x00549454
	public bool method_1(EndPoint address, out GClass3085 connection, out byte error)
	{
		int key = GClass3085.CreateHash(address);
		return this.method_2(this.Dictionary_1, key, out connection, out error);
	}

	// Token: 0x0600C507 RID: 50439 RVA: 0x001FA1CC File Offset: 0x001F83CC
	public bool method_2(Dictionary<int, GClass3085> dictionary, int key, out GClass3085 connection, out byte error)
	{
		if (dictionary.TryGetValue(key, out connection))
		{
			error = 0;
			return true;
		}
		error = 2;
		return false;
	}

	// Token: 0x0600C508 RID: 50440 RVA: 0x0054B278 File Offset: 0x00549478
	public GClass3085 method_3(int index, GClass3083 address)
	{
		GClass3085 gclass;
		byte b;
		if (this.method_1(address, out gclass, out b))
		{
			return gclass;
		}
		gclass = new GClass3085(index, this.Gclass3092_0, address, this.Gclass3070_0);
		this.Dictionary_0.Add(gclass.Index, gclass);
		this.Dictionary_1.Add(gclass.Hash, gclass);
		return gclass;
	}

	// Token: 0x0600C509 RID: 50441 RVA: 0x001FA1E3 File Offset: 0x001F83E3
	public void method_4(GClass3085 connection)
	{
		this.List_0.Add(connection);
	}

	// Token: 0x0600C50A RID: 50442 RVA: 0x0054B2D0 File Offset: 0x005494D0
	public void method_5()
	{
		foreach (GClass3085 gclass in this.List_0)
		{
			this.Dictionary_0.Remove(gclass.Index);
			this.Dictionary_1.Remove(gclass.Hash);
		}
		this.List_0.Clear();
	}

	// Token: 0x0600C50B RID: 50443 RVA: 0x0054B34C File Offset: 0x0054954C
	public void method_6(GClass3085 connection, byte[] bufferArray)
	{
		byte reason = GClass3069.Read<byte>(bufferArray, 0);
		this.Dictionary_2[connection.Index] = new GStruct418
		{
			Address = connection.Address,
			Port = connection.Port,
			Reason = (SystemReasonDisconnection)reason
		};
		this.method_4(connection);
	}

	// Token: 0x0600C50C RID: 50444 RVA: 0x001FA1F1 File Offset: 0x001F83F1
	public int Connect(int index, string address, int port, out byte error)
	{
		this.Gclass3083_0 = new GClass3083(IPAddress.Parse(address), port);
		GClass3085 gclass = this.method_3(index, this.Gclass3083_0);
		gclass.Connect();
		error = 0;
		return gclass.Index;
	}

	// Token: 0x0600C50D RID: 50445 RVA: 0x0054B3A4 File Offset: 0x005495A4
	public bool Disconnect(int index, out byte error)
	{
		GClass3085 gclass;
		if (this.method_0(index, out gclass, out error))
		{
			gclass.Disconnect(0);
			return true;
		}
		return false;
	}

	// Token: 0x0600C50E RID: 50446 RVA: 0x0054B3C8 File Offset: 0x005495C8
	public void GetConnectionInfo(int index, out string address, out int port, out byte error)
	{
		GClass3085 gclass;
		if (this.method_0(index, out gclass, out error))
		{
			gclass.GetInformation(out address, out port, out error);
			return;
		}
		address = null;
		port = 0;
	}

	// Token: 0x0600C50F RID: 50447 RVA: 0x0054B3F4 File Offset: 0x005495F4
	public int GetRtt(int index, out byte error)
	{
		GClass3085 gclass;
		if (this.method_0(index, out gclass, out error))
		{
			return gclass.GetRtt();
		}
		return 0;
	}

	// Token: 0x0600C510 RID: 50448 RVA: 0x0054B418 File Offset: 0x00549618
	public int GetLossPercent(int index, out byte error)
	{
		GClass3085 gclass;
		if (this.method_0(index, out gclass, out error))
		{
			return gclass.GetLossPercent();
		}
		return 0;
	}

	// Token: 0x0600C511 RID: 50449 RVA: 0x0054B43C File Offset: 0x0054963C
	public int GetLossCount(int index, out byte error)
	{
		GClass3085 gclass;
		if (this.method_0(index, out gclass, out error))
		{
			return gclass.GetLossCount();
		}
		return 0;
	}

	// Token: 0x0600C512 RID: 50450 RVA: 0x0054B460 File Offset: 0x00549660
	public int EarlyUpdate(float maxSpendTime)
	{
		int num = 0;
		bool flag = false;
		this.method_5();
		this.Stopwatch_0.Reset();
		this.Stopwatch_0.Start();
		try
		{
			while (this.Gclass3092_0.Receive(this.Byte_0, out this.Int_2, this.Gclass3083_0))
			{
				GClass3085 gclass;
				byte b;
				if (!this.method_1(this.Gclass3083_0, out gclass, out b))
				{
					if (this.Boolean_0)
					{
						continue;
					}
					this.IpendPoint_0 = this.Gclass3083_0.DeepCopyIPEndPoint();
					gclass = this.method_3(this.NextConnectionIndex, new GClass3083(this.IpendPoint_0.Address, this.IpendPoint_0.Port));
				}
				gclass.HandelReceive(this.Byte_0, this.Int_2);
				num++;
				if (this.Stopwatch_0.ElapsedSeconds() >= maxSpendTime)
				{
					flag = true;
					break;
				}
			}
		}
		catch (Exception arg)
		{
			this.Logger.LogWarn(string.Format("Error while receiving data from socket: {0}", arg), Array.Empty<object>());
		}
		this.Stopwatch_0.Stop();
		foreach (KeyValuePair<int, GClass3085> keyValuePair in this.Dictionary_0)
		{
			int num2;
			GClass3085 gclass2;
			keyValuePair.Deconstruct(out num2, out gclass2);
			gclass2.Update();
		}
		if (!flag)
		{
			return -1;
		}
		return num;
	}

	// Token: 0x0600C513 RID: 50451 RVA: 0x0054B5C0 File Offset: 0x005497C0
	public void LateUpdate()
	{
		foreach (KeyValuePair<int, GClass3085> keyValuePair in this.Dictionary_0)
		{
			int num;
			GClass3085 gclass;
			keyValuePair.Deconstruct(out num, out gclass);
			gclass.LateUpdate();
		}
	}

	// Token: 0x0600C514 RID: 50452 RVA: 0x0054B620 File Offset: 0x00549820
	public bool Send(int index, GClass3089 message, out byte error)
	{
		GClass3085 gclass;
		if (this.method_0(index, out gclass, out error))
		{
			gclass.Send(message);
			return true;
		}
		return false;
	}

	// Token: 0x0600C515 RID: 50453 RVA: 0x0054B644 File Offset: 0x00549844
	public bool Receive(out int index, out GClass3089 message, out byte error)
	{
		foreach (KeyValuePair<int, GClass3085> keyValuePair in this.Dictionary_0)
		{
			int num;
			GClass3085 gclass;
			keyValuePair.Deconstruct(out num, out gclass);
			GClass3085 gclass2 = gclass;
			if (gclass2.Receive(out message))
			{
				index = gclass2.Index;
				error = 0;
				if (message.Type == NetworkSystemMessageType.Disconnect)
				{
					this.method_6(gclass2, message.Buffer.Array);
				}
				return true;
			}
		}
		index = 0;
		message = null;
		error = 0;
		return false;
	}

	// Token: 0x0600C516 RID: 50454 RVA: 0x001FA221 File Offset: 0x001F8421
	public void Shutdown()
	{
		this.Gclass3092_0.Shutdown();
	}

	// Token: 0x0600C517 RID: 50455 RVA: 0x0054B6E4 File Offset: 0x005498E4
	public GStruct420 GetStatistics(int index)
	{
		GClass3085 gclass;
		byte b;
		if (this.method_0(index, out gclass, out b))
		{
			return gclass.GetStatistics();
		}
		return default(GStruct420);
	}

	// Token: 0x0600C518 RID: 50456 RVA: 0x0054B710 File Offset: 0x00549910
	public GStruct418 GetDisconnectionInformation(int index)
	{
		GStruct418 result;
		if (this.Dictionary_2.TryGetValue(index, out result))
		{
			return result;
		}
		return default(GStruct418);
	}

	// Token: 0x04009B53 RID: 39763
	[NonSerialized]
	public Dictionary<int, GClass3085> Dictionary_0 = new Dictionary<int, GClass3085>();

	// Token: 0x04009B54 RID: 39764
	[NonSerialized]
	public Dictionary<int, GClass3085> Dictionary_1 = new Dictionary<int, GClass3085>();

	// Token: 0x04009B55 RID: 39765
	[NonSerialized]
	public Dictionary<int, GStruct418> Dictionary_2 = new Dictionary<int, GStruct418>();

	// Token: 0x04009B56 RID: 39766
	public GClass727 Logger = new GClass727();

	// Token: 0x04009B57 RID: 39767
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009B58 RID: 39768
	[NonSerialized]
	public GClass3092 Gclass3092_0;

	// Token: 0x04009B59 RID: 39769
	[NonSerialized]
	public GClass3083 Gclass3083_0;

	// Token: 0x04009B5A RID: 39770
	[NonSerialized]
	public IPEndPoint IpendPoint_0;

	// Token: 0x04009B5B RID: 39771
	[NonSerialized]
	public GClass3070 Gclass3070_0;

	// Token: 0x04009B5C RID: 39772
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04009B5D RID: 39773
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x04009B5E RID: 39774
	[NonSerialized]
	public int Int_2;

	// Token: 0x04009B5F RID: 39775
	[NonSerialized]
	public Stopwatch Stopwatch_0 = new Stopwatch();

	// Token: 0x04009B60 RID: 39776
	[NonSerialized]
	public List<GClass3085> List_0 = new List<GClass3085>();
}
