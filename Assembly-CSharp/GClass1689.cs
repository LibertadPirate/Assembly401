using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000F3D RID: 3901
public class GClass1689 : GInterface382
{
	// Token: 0x1700119C RID: 4508
	// (get) Token: 0x06007A24 RID: 31268 RVA: 0x001C9AD5 File Offset: 0x001C7CD5
	// (set) Token: 0x06007A25 RID: 31269 RVA: 0x001C9ADD File Offset: 0x001C7CDD
	public Vector3 Position { get; set; }

	// Token: 0x1700119D RID: 4509
	// (get) Token: 0x06007A26 RID: 31270 RVA: 0x001C9AE6 File Offset: 0x001C7CE6
	// (set) Token: 0x06007A27 RID: 31271 RVA: 0x001C9AEE File Offset: 0x001C7CEE
	public int ExfiltrationId { get; set; }

	// Token: 0x1700119E RID: 4510
	// (get) Token: 0x06007A28 RID: 31272 RVA: 0x001C9AF7 File Offset: 0x001C7CF7
	// (set) Token: 0x06007A29 RID: 31273 RVA: 0x001C9AFF File Offset: 0x001C7CFF
	public string EntryPoint { get; set; }

	// Token: 0x06007A2A RID: 31274 RVA: 0x001C9B08 File Offset: 0x001C7D08
	public GClass1689()
	{
	}

	// Token: 0x06007A2B RID: 31275 RVA: 0x001C9B10 File Offset: 0x001C7D10
	public GClass1689(Vector3 position, int exfiltrationId, string entryPoint)
	{
		this.Position = position;
		this.ExfiltrationId = exfiltrationId;
		this.EntryPoint = entryPoint;
	}

	// Token: 0x06007A2C RID: 31276 RVA: 0x001C9B2D File Offset: 0x001C7D2D
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteVector3(this.Position);
		writer.WriteInt(this.ExfiltrationId);
		writer.WriteString(this.EntryPoint);
	}

	// Token: 0x06007A2D RID: 31277 RVA: 0x001C9B53 File Offset: 0x001C7D53
	public void Deserialize(EFTReaderClass reader)
	{
		this.Position = reader.ReadVector3();
		this.ExfiltrationId = reader.ReadInt();
		this.EntryPoint = reader.ReadString();
	}

	// Token: 0x040066E1 RID: 26337
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040066E2 RID: 26338
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040066E3 RID: 26339
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
