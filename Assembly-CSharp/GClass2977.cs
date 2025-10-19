using System;
using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020017AA RID: 6058
public class GClass2977 : IDisposable
{
	// Token: 0x0600BF6A RID: 49002 RVA: 0x00539BA0 File Offset: 0x00537DA0
	public GClass2977(GClass2958 observedPlayerControllers)
	{
		this.Gclass2958_0 = observedPlayerControllers;
		GClass2978.Initialization();
	}

	// Token: 0x0600BF6B RID: 49003 RVA: 0x00539BF0 File Offset: 0x00537DF0
	public void OnSpawnObservedPlayer(GStruct416 networkMessage)
	{
		GClass1283 gclass = PacketToEFTReaderAbstractClass.Get(networkMessage.buffer);
		try
		{
			byte b = gclass.ReadByte();
			ArraySegment<byte> segment = gclass.ReadBytesAndSizeSegment();
			this.method_0((int)b, segment);
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3560>().Invoke((int)b);
		}
		finally
		{
			gclass.Dispose();
		}
	}

	// Token: 0x0600BF6C RID: 49004 RVA: 0x00539C4C File Offset: 0x00537E4C
	public void OnSpawnObservedPlayers(GStruct416 networkMessage)
	{
		GClass1283 gclass = PacketToEFTReaderAbstractClass.Get(networkMessage.buffer);
		try
		{
			byte b = gclass.ReadByte();
			for (int i = 0; i < (int)b; i++)
			{
				byte b2 = gclass.ReadByte();
				ArraySegment<byte> segment = gclass.ReadBytesAndSizeSegment();
				this.method_0((int)b2, segment);
				GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3560>().Invoke((int)b2);
			}
		}
		finally
		{
			gclass.Dispose();
		}
	}

	// Token: 0x0600BF6D RID: 49005 RVA: 0x00539CBC File Offset: 0x00537EBC
	public void OnChangeFramerate(GStruct416 networkMessage)
	{
		GClass1283 reader = PacketToEFTReaderAbstractClass.Get(networkMessage.buffer);
		GStruct332 gstruct = default(GStruct332);
		gstruct.Deserialize(reader);
		foreach (ObservedPlayerControllerClass observedPlayerControllerClass in this.Gclass2958_0.Values)
		{
			observedPlayerControllerClass.Interpolator.SetRemoteFramerate((int)gstruct.FixedFramerate);
		}
	}

	// Token: 0x0600BF6E RID: 49006 RVA: 0x00539D3C File Offset: 0x00537F3C
	public void OnSnapshotObservedPlayers(GStruct416 networkMessage)
	{
		this.List_0.Add(GClass3068.Get(networkMessage.buffer.Array, networkMessage.buffer.Offset, networkMessage.buffer.Count));
		GClass2978.OnSnapshot();
	}

	// Token: 0x0600BF6F RID: 49007 RVA: 0x00539D8C File Offset: 0x00537F8C
	public void OnCommandsObservedPlayers(GStruct416 networkMessage)
	{
		this.List_1.Add(GClass3068.Get(networkMessage.buffer.Array, networkMessage.buffer.Offset, networkMessage.buffer.Count));
		GClass2978.OnCommands();
	}

	// Token: 0x0600BF70 RID: 49008 RVA: 0x00539DDC File Offset: 0x00537FDC
	public void method_0(int id, ArraySegment<byte> segment)
	{
		GClass1283 gclass = PacketToEFTReaderAbstractClass.Get(segment);
		try
		{
			GStruct330 message = default(GStruct330);
			message.Deserialize(gclass);
			this.method_1(id, message);
		}
		finally
		{
			gclass.Dispose();
		}
	}

	// Token: 0x0600BF71 RID: 49009 RVA: 0x001F6E84 File Offset: 0x001F5084
	public void method_1(int id, GStruct330 message)
	{
		this.Gclass2958_0.CreateInstance(id, message).HandleExceptions();
	}

	// Token: 0x0600BF72 RID: 49010 RVA: 0x001F6E98 File Offset: 0x001F5098
	public void RemoveObservedController(ObservedPlayerControllerClass controller, float remoteTime)
	{
		this.Gclass2958_0.RemoveInstance(controller.Id);
	}

	// Token: 0x0600BF73 RID: 49011 RVA: 0x00539E24 File Offset: 0x00538024
	public void ManualUpdate()
	{
		GClass2978.OnUpdate();
		foreach (ObservedPlayerControllerClass observedPlayerControllerClass in this.Gclass2958_0.Values)
		{
			observedPlayerControllerClass.ManualUpdate();
		}
		this.JobHandle_0 = GClass2976.Run(this.Gclass2958_0, this.List_0, this.List_1, Time.time, Time.deltaTime);
	}

	// Token: 0x0600BF74 RID: 49012 RVA: 0x00539EA8 File Offset: 0x005380A8
	public void ManualLateUpdate()
	{
		GClass2978.OnLateUpdate();
		DateTime now = DateTime.Now;
		this.JobHandle_0.Complete();
		this.lastWorldTime = GStruct340.WorldTime;
		for (int i = 0; i < this.List_0.Count; i++)
		{
			GClass3068.Return(this.List_0[i]);
		}
		this.List_0.Clear();
		int num = Math.Min(512, this.List_1.Count);
		if (num > 0)
		{
			for (int j = 0; j < num; j++)
			{
				GClass3068.Return(this.List_1[j]);
			}
			this.List_1.RemoveRange(0, num);
		}
		for (int k = 0; k < GStruct338.ObservedPlayerCount; k++)
		{
			if (GStruct338.ObservedPlayerControllerExists[k])
			{
				int key = GStruct338.ObservedPlayers[k];
				ObservedPlayerControllerClass observedPlayerControllerClass = this.Gclass2958_0[key];
				GStruct341 nextModel = GStruct338.ObservedPlayerModels[k];
				observedPlayerControllerClass.Apply(nextModel);
			}
		}
		for (int l = 0; l < GStruct338.ObservedPlayerCount; l++)
		{
			for (int m = 0; m < GStruct338.SnapshotMessageCount; m++)
			{
				if (GStruct338.SnapshotMessageExists[l, m])
				{
					GStruct338.SnapshotMessages[l, m].remoteTime = (double)GStruct338.SnapshotMessages[l, m].WorldTime;
				}
			}
		}
		GClass2978.OnLateUpdateFinished(now);
		GClass2978.Update();
	}

	// Token: 0x0600BF75 RID: 49013 RVA: 0x0053A000 File Offset: 0x00538200
	public void Dispose()
	{
		foreach (ObservedPlayerControllerClass observedPlayerControllerClass in this.Gclass2958_0.Values)
		{
			observedPlayerControllerClass.Dispose();
		}
		this.Gclass2958_0.Clear();
	}

	// Token: 0x04009848 RID: 38984
	public float lastWorldTime;

	// Token: 0x04009849 RID: 38985
	public int lastRemoteFrame;

	// Token: 0x0400984A RID: 38986
	[NonSerialized]
	public GClass2958 Gclass2958_0;

	// Token: 0x0400984B RID: 38987
	[NonSerialized]
	public List<ArraySegment<byte>> List_0 = new List<ArraySegment<byte>>(256);

	// Token: 0x0400984C RID: 38988
	[NonSerialized]
	public List<ArraySegment<byte>> List_1 = new List<ArraySegment<byte>>(256);

	// Token: 0x0400984D RID: 38989
	[NonSerialized]
	public JobHandle JobHandle_0;

	// Token: 0x0400984E RID: 38990
	public readonly GStruct341[] Models = new GStruct341[256];

	// Token: 0x0400984F RID: 38991
	[NonSerialized]
	public DateTime DateTime_0;
}
