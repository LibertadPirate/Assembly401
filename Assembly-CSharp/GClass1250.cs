using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using ComponentAce.Compression.Libs.zlib;
using Koenigz.PerfectCulling;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;

// Token: 0x02000C1A RID: 3098
public class GClass1250 : IDisposable
{
	// Token: 0x17000DCE RID: 3534
	// (get) Token: 0x06005F96 RID: 24470 RVA: 0x001B7D3A File Offset: 0x001B5F3A
	public int NumCells
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000DCF RID: 3535
	// (get) Token: 0x06005F97 RID: 24471 RVA: 0x001B7D42 File Offset: 0x001B5F42
	public List<GuidReference> GroupMapping
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x06005F98 RID: 24472 RVA: 0x003FD9EC File Offset: 0x003FBBEC
	public int GetGroupIndex(GuidReference groupGuid)
	{
		for (int i = 0; i < this.GroupMapping.Count; i++)
		{
			if (this.GroupMapping[i] == groupGuid)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x17000DD0 RID: 3536
	// (get) Token: 0x06005F99 RID: 24473 RVA: 0x001B7D4A File Offset: 0x001B5F4A
	public bool IsValid
	{
		get
		{
			return this.Byte_0 != null;
		}
	}

	// Token: 0x17000DD1 RID: 3537
	// (get) Token: 0x06005F9A RID: 24474 RVA: 0x001B7D55 File Offset: 0x001B5F55
	public MemoryHandle Handle
	{
		get
		{
			return this.MemoryHandle_0;
		}
	}

	// Token: 0x06005F9B RID: 24475 RVA: 0x001B7D5D File Offset: 0x001B5F5D
	public GClass1250.GClass1251 AllocateDecompressor()
	{
		return new GClass1250.GClass1251(this);
	}

	// Token: 0x06005F9C RID: 24476 RVA: 0x003FDA28 File Offset: 0x003FBC28
	public void LoadSync(string filePath)
	{
		this.Byte_0 = File.ReadAllBytes(filePath);
		if (this.Byte_0 != null)
		{
			GClass712.Debug(string.Format("Culling data loaded, size={0}", this.Byte_0.Length));
			return;
		}
		GClass712.Error("Culling data file failed to load " + filePath + ". Probably it was not exported properly.");
	}

	// Token: 0x06005F9D RID: 24477 RVA: 0x003FDA7C File Offset: 0x003FBC7C
	public void PostLoadInitialize()
	{
		try
		{
			this.Gclass1231_0 = new GClass1231();
			this.ReadOnlyMemory_0 = new ReadOnlyMemory<byte>(this.Byte_0);
			this.MemoryHandle_0 = this.ReadOnlyMemory_0.Pin();
			this.Int_0 = this.method_2();
			this.Int_1 = this.Byte_0.Length - (4 + 4 * this.Int_0);
			this.method_0();
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message + "\n" + ex.StackTrace);
		}
	}

	// Token: 0x06005F9E RID: 24478 RVA: 0x003FDB10 File Offset: 0x003FBD10
	public void method_0()
	{
		this.List_0 = new List<GuidReference>();
		int num = this.method_1();
		int num2 = 4;
		for (int i = 0; i < num; i++)
		{
			int num3 = BitConverter.ToInt32(this.Byte_0, num2);
			num2 += 4;
			ReadOnlySpan<byte> readOnlySpan = new ReadOnlySpan<byte>(this.Byte_0, num2, num3);
			GuidReference item = new GuidReference(readOnlySpan.ToArray());
			this.List_0.Add(item);
			num2 += num3;
		}
	}

	// Token: 0x06005F9F RID: 24479 RVA: 0x003FDB7C File Offset: 0x003FBD7C
	public List<OrientedBounds> GetCellsBounds()
	{
		List<OrientedBounds> list = new List<OrientedBounds>();
		for (int i = 0; i < this.Int_0; i++)
		{
			GClass1250.GStruct112 cellBounds = this.GetCellBounds(i);
			list.Add(new OrientedBounds
			{
				bounds = new Bounds(cellBounds.center, cellBounds.size),
				rotation = cellBounds.rotation
			});
		}
		return list;
	}

	// Token: 0x06005FA0 RID: 24480 RVA: 0x001B7D65 File Offset: 0x001B5F65
	public unsafe int method_1()
	{
		return *(int*)this.MemoryHandle_0.Pointer;
	}

	// Token: 0x06005FA1 RID: 24481 RVA: 0x001B7D73 File Offset: 0x001B5F73
	public unsafe int method_2()
	{
		return *(int*)((byte*)((byte*)this.MemoryHandle_0.Pointer + this.Byte_0.Length) - 4);
	}

	// Token: 0x06005FA2 RID: 24482 RVA: 0x001B7D8C File Offset: 0x001B5F8C
	public unsafe int method_3(int cellIndex)
	{
		return *(int*)((byte*)((byte*)this.MemoryHandle_0.Pointer + this.method_4(cellIndex)) + sizeof(GClass1250.GStruct112));
	}

	// Token: 0x06005FA3 RID: 24483 RVA: 0x001B7DA9 File Offset: 0x001B5FA9
	public unsafe int method_4(int cellIndex)
	{
		return *(int*)((byte*)((byte*)this.MemoryHandle_0.Pointer + this.Int_1) + 4 * cellIndex);
	}

	// Token: 0x06005FA4 RID: 24484 RVA: 0x001B7DC2 File Offset: 0x001B5FC2
	public int method_5(int cellIndex)
	{
		return this.method_4(cellIndex) + sizeof(GClass1250.GStruct112) + 4;
	}

	// Token: 0x06005FA5 RID: 24485 RVA: 0x001B7DD4 File Offset: 0x001B5FD4
	public unsafe GClass1250.GStruct112 GetCellBounds(int cellIndex)
	{
		return *(GClass1250.GStruct112*)((byte*)this.MemoryHandle_0.Pointer + this.method_4(cellIndex));
	}

	// Token: 0x06005FA6 RID: 24486 RVA: 0x001B7DEE File Offset: 0x001B5FEE
	public static string GetPackedFilePathForGrid(PerfectCullingAdaptiveGrid grid)
	{
		return Path.Combine(Application.streamingAssetsPath, "Culling_Data", grid.GridHash + "_packed_cull.bytes");
	}

	// Token: 0x06005FA7 RID: 24487 RVA: 0x001B7E0F File Offset: 0x001B600F
	public void Dispose()
	{
		this.MemoryHandle_0.Dispose();
		this.Byte_0 = null;
		this.Gclass1231_0 = null;
	}

	// Token: 0x04005447 RID: 21575
	public const string PACKED_FILE_EXT = "_packed_cull.bytes";

	// Token: 0x04005448 RID: 21576
	[NonSerialized]
	public GClass1231 Gclass1231_0;

	// Token: 0x04005449 RID: 21577
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400544A RID: 21578
	[NonSerialized]
	public byte[] Byte_0;

	// Token: 0x0400544B RID: 21579
	[NonSerialized]
	public ReadOnlyMemory<byte> ReadOnlyMemory_0;

	// Token: 0x0400544C RID: 21580
	[NonSerialized]
	public MemoryHandle MemoryHandle_0;

	// Token: 0x0400544D RID: 21581
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400544E RID: 21582
	[NonSerialized]
	public ReadOnlyMemory<int> ReadOnlyMemory_1;

	// Token: 0x0400544F RID: 21583
	[NonSerialized]
	public List<GuidReference> List_0;

	// Token: 0x02002706 RID: 9990
	public class GClass1251 : IDisposable
	{
		// Token: 0x06011B27 RID: 72487 RVA: 0x0066DDD4 File Offset: 0x0066BFD4
		public GClass1251(GClass1250 packedCullingGridData)
		{
			this.Gclass1231_0 = new GClass1231();
			this.Gclass1250_0 = packedCullingGridData;
			this.Byte_1 = this.Gclass1250_0.Byte_0;
			this.Byte_0 = GClass1250.GClass1251.ArrayPool_0.Rent(262140);
			this.Gclass1222_0 = GClass1245.AllocateCellArray();
			this.Int_1 = this.Gclass1250_0.List_0.Count;
			this.Byte_2 = GClass1250.GClass1251.ArrayPool_0.Rent(this.Int_1);
			this.Zstream_0 = new ZStream();
			this.Zstream_0.inflateInit();
		}

		// Token: 0x06011B28 RID: 72488 RVA: 0x0066DE70 File Offset: 0x0066C070
		public int DecompressCullingCell(int cellIndex, int targetGroupId, VisibilityIndicesClass<ushort> outputArray)
		{
			int next_in_index = this.Gclass1250_0.method_5(cellIndex);
			int num = this.Gclass1250_0.method_3(cellIndex);
			if (num == 0)
			{
				return 0;
			}
			this.Zstream_0.inflateReset();
			this.Zstream_0.next_in = this.Byte_1;
			this.Zstream_0.next_in_index = next_in_index;
			this.Zstream_0.avail_in = num;
			this.Zstream_0.avail_out = this.Byte_0.Length;
			this.Zstream_0.next_out = this.Byte_0;
			this.Zstream_0.next_out_index = 0;
			this.Zstream_0.inflate(0);
			int num2 = (int)this.Byte_0[0];
			int num3 = 1;
			for (int i = 0; i < num2; i++)
			{
				byte b = this.Byte_0[num3];
				num3++;
				ushort num4 = BitConverter.ToUInt16(this.Byte_0, num3);
				num3 += 2;
				if (num4 > 0)
				{
					ushort num5 = BitConverter.ToUInt16(this.Byte_0, num3);
					num3 += 2;
					if (targetGroupId == (int)b)
					{
						this.method_0(this.Byte_0, num3, (int)num4, outputArray);
						return (int)num4;
					}
					num3 += (int)num5;
				}
			}
			return 0;
		}

		// Token: 0x06011B29 RID: 72489 RVA: 0x0066DF84 File Offset: 0x0066C184
		public void DecompressCullingCell(int cellIndex, GDelegate40 callbackPerCullingGroupInCell)
		{
			int next_in_index = this.Gclass1250_0.method_5(cellIndex);
			int num = this.Gclass1250_0.method_3(cellIndex);
			if (num == 0)
			{
				return;
			}
			this.Zstream_0.inflateReset();
			this.Zstream_0.next_in = this.Byte_1;
			this.Zstream_0.next_in_index = next_in_index;
			this.Zstream_0.avail_in = num;
			this.Zstream_0.avail_out = this.Byte_0.Length;
			this.Zstream_0.next_out = this.Byte_0;
			this.Zstream_0.next_out_index = 0;
			this.Zstream_0.inflate(0);
			int num2 = (int)this.Byte_0[0];
			int num3 = 1;
			for (int i = 0; i < this.Int_1; i++)
			{
				this.Byte_2[i] = 0;
			}
			for (int j = 0; j < num2; j++)
			{
				byte b = this.Byte_0[num3];
				num3++;
				ushort num4 = BitConverter.ToUInt16(this.Byte_0, num3);
				num3 += 2;
				if (num4 > 0)
				{
					this.Byte_2[(int)b] = 1;
					ushort num5 = BitConverter.ToUInt16(this.Byte_0, num3);
					num3 += 2;
					this.method_0(this.Byte_0, num3, (int)num4, this.Gclass1222_0);
					callbackPerCullingGroupInCell(new GStruct113((int)b, this.Gclass1222_0));
					num3 += (int)num5;
				}
			}
			for (int k = 0; k < this.Int_1; k++)
			{
				if (this.Byte_2[k] == 0)
				{
					callbackPerCullingGroupInCell(new GStruct113(k, null));
				}
			}
		}

		// Token: 0x06011B2A RID: 72490 RVA: 0x0066E0F8 File Offset: 0x0066C2F8
		public int method_0(byte[] compressedIndices, int readOffset, int numIndices, VisibilityIndicesClass<ushort> outIndices)
		{
			outIndices.Clear();
			this.Gclass1231_0.Reset(compressedIndices);
			this.Gclass1231_0.SetOffset(readOffset);
			ushort num = 0;
			for (int i = 0; i < numIndices; i++)
			{
				uint num2 = this.Gclass1231_0.Read(2);
				uint bits = PerfectCullingVolumeBakeData.BITS[(int)num2];
				uint num3 = this.Gclass1231_0.Read((int)bits);
				num += (ushort)num3;
				if (num3 < 15U)
				{
					if (outIndices.Count >= outIndices.Buffer.Length)
					{
						break;
					}
					outIndices.Add(num);
				}
			}
			return this.Gclass1231_0.Position;
		}

		// Token: 0x06011B2B RID: 72491 RVA: 0x0066E18C File Offset: 0x0066C38C
		public void Dispose()
		{
			GClass1250.GClass1251.ArrayPool_0.Return(this.Byte_2, false);
			this.Byte_2 = null;
			this.Zstream_0.free();
			this.Zstream_0 = null;
			GClass1245.ReuseCellArray(this.Gclass1222_0);
			this.Gclass1222_0 = null;
			GClass1250.GClass1251.ArrayPool_0.Return(this.Byte_0, false);
			this.Byte_0 = null;
			this.Gclass1231_0 = null;
		}

		// Token: 0x0400E2D1 RID: 58065
		[NonSerialized]
		public const int Int_0 = 262140;

		// Token: 0x0400E2D2 RID: 58066
		[NonSerialized]
		public static ArrayPool<byte> ArrayPool_0 = ArrayPool<byte>.Shared;

		// Token: 0x0400E2D3 RID: 58067
		[NonSerialized]
		public GClass1250 Gclass1250_0;

		// Token: 0x0400E2D4 RID: 58068
		[NonSerialized]
		public byte[] Byte_0;

		// Token: 0x0400E2D5 RID: 58069
		[NonSerialized]
		public GClass1231 Gclass1231_0;

		// Token: 0x0400E2D6 RID: 58070
		[NonSerialized]
		public VisibilityIndicesClass<ushort> Gclass1222_0;

		// Token: 0x0400E2D7 RID: 58071
		[NonSerialized]
		public ZStream Zstream_0;

		// Token: 0x0400E2D8 RID: 58072
		[NonSerialized]
		public byte[] Byte_1;

		// Token: 0x0400E2D9 RID: 58073
		[NonSerialized]
		public byte[] Byte_2;

		// Token: 0x0400E2DA RID: 58074
		[NonSerialized]
		public int Int_1;
	}

	// Token: 0x02002707 RID: 9991
	public readonly struct GStruct112
	{
		// Token: 0x06011B2D RID: 72493 RVA: 0x00238379 File Offset: 0x00236579
		public override string ToString()
		{
			return string.Format("{0} | {1} | {2}", this.center, this.size, this.rotation);
		}

		// Token: 0x0400E2DB RID: 58075
		public readonly Vector3 center;

		// Token: 0x0400E2DC RID: 58076
		public readonly Vector3 size;

		// Token: 0x0400E2DD RID: 58077
		public readonly Quaternion rotation;
	}
}
