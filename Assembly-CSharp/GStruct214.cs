using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020010DD RID: 4317
public struct GStruct214 : GInterface119
{
	// Token: 0x060086B5 RID: 34485 RVA: 0x0048CFFC File Offset: 0x0048B1FC
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.Iteration);
		writer.Write(this.LastServerTime);
		writer.Write(this.ClientTime);
		writer.Write(this.TransformPosition);
		this.method_0(writer);
		this.method_2(writer);
		writer.Write(this.Rotation);
		writer.Write(this.MovementDirection);
		writer.Write((byte)this.State);
	}

	// Token: 0x060086B6 RID: 34486 RVA: 0x0048D06C File Offset: 0x0048B26C
	public void Deserialize(IDataReader reader)
	{
		this.Iteration = reader.ReadByte();
		this.LastServerTime = reader.ReadFloat();
		this.ClientTime = reader.ReadFloat();
		this.TransformPosition = reader.ReadVector3();
		this.method_1(reader);
		this.method_3(reader);
		this.Rotation = reader.ReadVector2();
		this.MovementDirection = reader.ReadVector2();
		this.State = (EPlayerState)reader.ReadByte();
	}

	// Token: 0x060086B7 RID: 34487 RVA: 0x001D1841 File Offset: 0x001CFA41
	public void method_0(GInterface131 writer)
	{
		writer.Write(this.Rotation.x);
		writer.Write(GClass1295.ScaleFloatToShort(this.Rotation.y, -90f, 90f));
	}

	// Token: 0x060086B8 RID: 34488 RVA: 0x001D1874 File Offset: 0x001CFA74
	public void method_1(IDataReader reader)
	{
		this.Rotation = new Vector2(reader.ReadFloat(), GClass1295.ScaleShortToFloat(reader.ReadInt16(), -90f, 90f));
	}

	// Token: 0x060086B9 RID: 34489 RVA: 0x0048D0DC File Offset: 0x0048B2DC
	public void method_2(GInterface131 writer)
	{
		writer.Write(GClass1295.ScaleFloatToByte(this.MovementDirection.x, -1f, 1f));
		writer.Write(GClass1295.ScaleFloatToByte(this.MovementDirection.y, -1f, 1f));
	}

	// Token: 0x060086BA RID: 34490 RVA: 0x001D189C File Offset: 0x001CFA9C
	public void method_3(IDataReader reader)
	{
		this.MovementDirection = new Vector2(GClass1295.ScaleByteToFloat(reader.ReadByte(), -1f, 1f), GClass1295.ScaleByteToFloat(reader.ReadByte(), -1f, 1f));
	}

	// Token: 0x1700148E RID: 5262
	// (get) Token: 0x060086BB RID: 34491 RVA: 0x001D18D3 File Offset: 0x001CFAD3
	// (set) Token: 0x060086BC RID: 34492 RVA: 0x001D18DB File Offset: 0x001CFADB
	public double remoteTime { readonly get; set; }

	// Token: 0x1700148F RID: 5263
	// (get) Token: 0x060086BD RID: 34493 RVA: 0x001D18E4 File Offset: 0x001CFAE4
	// (set) Token: 0x060086BE RID: 34494 RVA: 0x001D18EC File Offset: 0x001CFAEC
	public double localTime { readonly get; set; }

	// Token: 0x0400704E RID: 28750
	public byte Iteration;

	// Token: 0x0400704F RID: 28751
	public float LastServerTime;

	// Token: 0x04007050 RID: 28752
	public float ClientTime;

	// Token: 0x04007051 RID: 28753
	public Vector3 TransformPosition;

	// Token: 0x04007052 RID: 28754
	public Vector2 Rotation;

	// Token: 0x04007053 RID: 28755
	public Vector2 MovementDirection;

	// Token: 0x04007054 RID: 28756
	public EPlayerState State;

	// Token: 0x04007055 RID: 28757
	[NonSerialized]
	public const float Float_0 = -90f;

	// Token: 0x04007056 RID: 28758
	[NonSerialized]
	public const float Float_1 = 90f;

	// Token: 0x04007057 RID: 28759
	[NonSerialized]
	public const float Float_2 = -1f;

	// Token: 0x04007058 RID: 28760
	[NonSerialized]
	public const float Float_3 = 1f;

	// Token: 0x04007059 RID: 28761
	[CompilerGenerated]
	[NonSerialized]
	public double Double_0;

	// Token: 0x0400705A RID: 28762
	[CompilerGenerated]
	[NonSerialized]
	public double Double_1;
}
