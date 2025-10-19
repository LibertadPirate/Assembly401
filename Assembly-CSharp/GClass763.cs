using System;

// Token: 0x0200060A RID: 1546
public abstract class GClass763
{
	// Token: 0x060033F1 RID: 13297 RVA: 0x0033DE40 File Offset: 0x0033C040
	public static int Write(this byte[] buffer, GClass761 playerFrame, int offset = 0)
	{
		int num = offset;
		offset += playerFrame.WriteToBuffer(buffer, offset);
		return offset - num;
	}

	// Token: 0x060033F2 RID: 13298 RVA: 0x00199320 File Offset: 0x00197520
	public static void ReadPlayerFrame(this GClass761 playerFrame, byte[] buffer, ref int offset)
	{
		playerFrame.ReadFromBuffer(buffer, ref offset);
	}

	// Token: 0x060033F3 RID: 13299 RVA: 0x0019932A File Offset: 0x0019752A
	public static GClass761 ReadPlayerFrame(this byte[] buffer, ref int offset)
	{
		GClass761 gclass = new GClass761();
		gclass.ReadFromBuffer(buffer, ref offset);
		return gclass;
	}
}
