using System;
using System.IO;
using Koenigz.PerfectCulling;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;

// Token: 0x02000C11 RID: 3089
public class GClass1247
{
	// Token: 0x17000DCA RID: 3530
	// (get) Token: 0x06005F7C RID: 24444 RVA: 0x001B7C53 File Offset: 0x001B5E53
	public StreamingVolumeBakeDataIndex StreamData
	{
		get
		{
			return this.StreamingVolumeBakeDataIndex_0;
		}
	}

	// Token: 0x06005F7D RID: 24445 RVA: 0x003FD368 File Offset: 0x003FB568
	public int GetRuntimeMemorySizeBytes()
	{
		int num = 0;
		if (this.Bool_0)
		{
			num += this.Byte_1.Length;
		}
		return num + this.StreamingVolumeBakeDataIndex_0.IndexSizeBytes;
	}

	// Token: 0x06005F7E RID: 24446 RVA: 0x003FD39C File Offset: 0x003FB59C
	public GClass1247(StreamingVolumeBakeDataIndex streamData, string filePath, PerfectCullingCrossSceneVolume.BakeDescriptor.LoadMode loadMode)
	{
		this.Bool_0 = (loadMode == PerfectCullingCrossSceneVolume.BakeDescriptor.LoadMode.Memory);
		this.StreamingVolumeBakeDataIndex_0 = streamData;
		try
		{
			this.FileStream_0 = File.OpenRead(filePath);
		}
		catch (Exception)
		{
			Debug.LogWarning("Cant open file " + filePath);
			this.FileStream_0 = null;
		}
		this.Byte_0 = new byte[131070];
		this.Gclass1231_0 = new GClass1231();
		if (this.Bool_0)
		{
			this.Byte_1 = File.ReadAllBytes(filePath);
		}
	}

	// Token: 0x06005F7F RID: 24447 RVA: 0x003FD428 File Offset: 0x003FB628
	public void method_0(byte[] compressed, int offset, int len, VisibilityIndicesClass<ushort> indices)
	{
		indices.Clear();
		this.Gclass1231_0.Reset(compressed);
		this.Gclass1231_0.SetOffset(offset);
		ushort num = 0;
		for (int i = 0; i < len; i++)
		{
			uint num2 = this.Gclass1231_0.Read(2);
			uint bits = PerfectCullingVolumeBakeData.BITS[(int)num2];
			uint num3 = this.Gclass1231_0.Read((int)bits);
			num += (ushort)num3;
			if (num3 < 15U)
			{
				if (indices.Count >= indices.Buffer.Length)
				{
					break;
				}
				indices.Add(num);
			}
		}
	}

	// Token: 0x06005F80 RID: 24448 RVA: 0x003FD4B0 File Offset: 0x003FB6B0
	public void method_1(byte[] compressed, int len, VisibilityIndicesClass<ushort> indices)
	{
		indices.Clear();
		this.Gclass1231_0.Reset(compressed);
		ushort num = 0;
		for (int i = 0; i < len; i++)
		{
			uint num2 = this.Gclass1231_0.Read(2);
			uint bits = PerfectCullingVolumeBakeData.BITS[(int)num2];
			uint num3 = this.Gclass1231_0.Read((int)bits);
			num += (ushort)num3;
			if (num3 < 15U)
			{
				if (indices.Count >= indices.Buffer.Length)
				{
					break;
				}
				indices.Add(num);
			}
		}
	}

	// Token: 0x06005F81 RID: 24449 RVA: 0x003FD528 File Offset: 0x003FB728
	public int SampleByIndexFromDisk(int index, VisibilityIndicesClass<ushort> buffer)
	{
		if (this.FileStream_0 == null)
		{
			return 0;
		}
		VisibilitySetIndex visibilitySetIndex = this.StreamingVolumeBakeDataIndex_0.indices[index];
		if (visibilitySetIndex.dataLength == 0)
		{
			return 0;
		}
		if (this.Bool_0)
		{
			this.method_0(this.Byte_1, visibilitySetIndex.offset, (int)visibilitySetIndex.numDeltaValues, buffer);
			this.bytesRead += (int)visibilitySetIndex.dataLength;
			return (int)visibilitySetIndex.dataLength;
		}
		this.FileStream_0.Seek((long)visibilitySetIndex.offset, SeekOrigin.Begin);
		int num = 0;
		do
		{
			int num2 = this.FileStream_0.Read(this.Byte_0, num, (int)visibilitySetIndex.dataLength - num);
			this.readOps++;
			if (num2 == 0)
			{
				break;
			}
			num += num2;
		}
		while (num != (int)visibilitySetIndex.dataLength);
		this.method_1(this.Byte_0, (int)visibilitySetIndex.numDeltaValues, buffer);
		this.bytesRead += (int)visibilitySetIndex.dataLength;
		return (int)visibilitySetIndex.dataLength;
	}

	// Token: 0x06005F82 RID: 24450 RVA: 0x003FD624 File Offset: 0x003FB824
	public void Dispose()
	{
		if (this.FileStream_0 != null)
		{
			this.FileStream_0.Close();
			this.FileStream_0.Dispose();
			this.FileStream_0 = null;
		}
		this.Byte_1 = null;
		this.Gclass1231_0 = null;
		this.Byte_0 = null;
		this.StreamingVolumeBakeDataIndex_0 = null;
	}

	// Token: 0x04005424 RID: 21540
	[NonSerialized]
	public StreamingVolumeBakeDataIndex StreamingVolumeBakeDataIndex_0;

	// Token: 0x04005425 RID: 21541
	[NonSerialized]
	public FileStream FileStream_0;

	// Token: 0x04005426 RID: 21542
	[NonSerialized]
	public GClass1231 Gclass1231_0;

	// Token: 0x04005427 RID: 21543
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x04005428 RID: 21544
	[NonSerialized]
	public byte[] Byte_1;

	// Token: 0x04005429 RID: 21545
	public volatile int bytesRead;

	// Token: 0x0400542A RID: 21546
	public volatile int readOps;

	// Token: 0x0400542B RID: 21547
	[NonSerialized]
	public bool Bool_0;
}
