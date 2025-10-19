using System;

// Token: 0x0200060C RID: 1548
public abstract class GClass764
{
	// Token: 0x060033F7 RID: 13303 RVA: 0x0033DF2C File Offset: 0x0033C12C
	public static int Write(this byte[] buffer, GClass762 playerFrame, int offset = 0)
	{
		int num = offset;
		offset += playerFrame.WriteToBuffer(buffer, offset);
		return offset - num;
	}

	// Token: 0x060033F8 RID: 13304 RVA: 0x00199341 File Offset: 0x00197541
	public static GClass762 ReadObservedPlayerFrame(this byte[] buffer, ref int offset)
	{
		GClass762 gclass = new GClass762();
		gclass.ReadFromBuffer(buffer, ref offset);
		return gclass;
	}
}
