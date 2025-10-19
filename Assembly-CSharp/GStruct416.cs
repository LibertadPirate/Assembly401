using System;
using System.Runtime.CompilerServices;
using EFT.Network;

// Token: 0x02001883 RID: 6275
public struct GStruct416
{
	// Token: 0x17001F56 RID: 8022
	// (get) Token: 0x0600C47A RID: 50298 RVA: 0x001F9ACD File Offset: 0x001F7CCD
	// (set) Token: 0x0600C47B RID: 50299 RVA: 0x001F9AD5 File Offset: 0x001F7CD5
	public GClass3071 Connection { readonly get; set; }

	// Token: 0x17001F57 RID: 8023
	// (get) Token: 0x0600C47C RID: 50300 RVA: 0x001F9ADE File Offset: 0x001F7CDE
	// (set) Token: 0x0600C47D RID: 50301 RVA: 0x001F9AE6 File Offset: 0x001F7CE6
	public NetworkChannel Channel { readonly get; set; }

	// Token: 0x17001F58 RID: 8024
	// (get) Token: 0x0600C47E RID: 50302 RVA: 0x001F9AEF File Offset: 0x001F7CEF
	// (set) Token: 0x0600C47F RID: 50303 RVA: 0x001F9AF7 File Offset: 0x001F7CF7
	public short MessageType { readonly get; set; }

	// Token: 0x17001F59 RID: 8025
	// (get) Token: 0x0600C480 RID: 50304 RVA: 0x001F9B00 File Offset: 0x001F7D00
	// (set) Token: 0x0600C481 RID: 50305 RVA: 0x001F9B08 File Offset: 0x001F7D08
	public ArraySegment<byte> buffer { readonly get; set; }

	// Token: 0x0600C482 RID: 50306 RVA: 0x00549614 File Offset: 0x00547814
	public T ReadMessage<T>() where T : GInterface382, new()
	{
		GClass1283 gclass = PacketToEFTReaderAbstractClass.Get(this.buffer);
		T result = Activator.CreateInstance<T>();
		result.Deserialize(gclass);
		gclass.Dispose();
		return result;
	}

	// Token: 0x04009B0A RID: 39690
	[CompilerGenerated]
	[NonSerialized]
	public GClass3071 Gclass3071_0;

	// Token: 0x04009B0B RID: 39691
	[CompilerGenerated]
	[NonSerialized]
	public NetworkChannel NetworkChannel_0;

	// Token: 0x04009B0C RID: 39692
	[CompilerGenerated]
	[NonSerialized]
	public short Short_0;

	// Token: 0x04009B0D RID: 39693
	[CompilerGenerated]
	[NonSerialized]
	public ArraySegment<byte> ArraySegment_0;
}
