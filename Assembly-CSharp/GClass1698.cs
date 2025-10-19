using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F46 RID: 3910
public class GClass1698 : GInterface382
{
	// Token: 0x170011AC RID: 4524
	// (get) Token: 0x06007A68 RID: 31336 RVA: 0x001C9E93 File Offset: 0x001C8093
	// (set) Token: 0x06007A69 RID: 31337 RVA: 0x001C9E9B File Offset: 0x001C809B
	public GClass1698.GStruct160 Data { get; set; }

	// Token: 0x06007A6A RID: 31338 RVA: 0x001C9EA4 File Offset: 0x001C80A4
	public GClass1698()
	{
	}

	// Token: 0x06007A6B RID: 31339 RVA: 0x001C9EAC File Offset: 0x001C80AC
	public GClass1698(GClass1698.GStruct160 data)
	{
		this.Data = data;
	}

	// Token: 0x06007A6C RID: 31340 RVA: 0x001C9EBB File Offset: 0x001C80BB
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.Data.IsUsing);
		if (this.Data.IsUsing)
		{
			writer.WriteString(this.Data.ItemId);
		}
	}

	// Token: 0x06007A6D RID: 31341 RVA: 0x004658EC File Offset: 0x00463AEC
	public void Deserialize(EFTReaderClass reader)
	{
		bool isUsing;
		string itemId = (isUsing = reader.ReadBool()) ? reader.ReadString() : string.Empty;
		this.Data = new GClass1698.GStruct160
		{
			IsUsing = isUsing,
			ItemId = itemId
		};
	}

	// Token: 0x040066F1 RID: 26353
	[CompilerGenerated]
	[NonSerialized]
	public GClass1698.GStruct160 Gstruct160_0;

	// Token: 0x0200289C RID: 10396
	public struct GStruct160
	{
		// Token: 0x0400E925 RID: 59685
		public bool IsUsing;

		// Token: 0x0400E926 RID: 59686
		public string ItemId;
	}
}
