using System;
using System.Runtime.CompilerServices;

// Token: 0x02000F34 RID: 3892
public class GClass1680 : GInterface382
{
	// Token: 0x1700118D RID: 4493
	// (get) Token: 0x060079E2 RID: 31202 RVA: 0x001C9751 File Offset: 0x001C7951
	// (set) Token: 0x060079E3 RID: 31203 RVA: 0x001C9759 File Offset: 0x001C7959
	public string Size { get; set; }

	// Token: 0x060079E4 RID: 31204 RVA: 0x001C9762 File Offset: 0x001C7962
	public GClass1680()
	{
	}

	// Token: 0x060079E5 RID: 31205 RVA: 0x001C976A File Offset: 0x001C796A
	public GClass1680(string Size)
	{
		this.Size = Size;
	}

	// Token: 0x060079E6 RID: 31206 RVA: 0x001C9779 File Offset: 0x001C7979
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteString(this.Size);
	}

	// Token: 0x060079E7 RID: 31207 RVA: 0x001C9787 File Offset: 0x001C7987
	public void Deserialize(EFTReaderClass reader)
	{
		this.Size = reader.ReadString();
	}

	// Token: 0x040066D2 RID: 26322
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
