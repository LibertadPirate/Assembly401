using System;
using Comfort.Common;

// Token: 0x02000610 RID: 1552
public abstract class GClass767
{
	// Token: 0x0600340D RID: 13325 RVA: 0x0033E0FC File Offset: 0x0033C2FC
	public static int Write(this byte[] buffer, GClass766 info, int offset = 0)
	{
		int num = offset;
		if (info == null)
		{
			offset += buffer.Write(-1, offset);
		}
		else
		{
			offset += buffer.Write((int)info.StateName, offset);
		}
		return offset - num;
	}

	// Token: 0x0600340E RID: 13326 RVA: 0x0033E134 File Offset: 0x0033C334
	public static GClass766 ReadPlayerStateInfo(this byte[] buffer, ref int offset)
	{
		int num = buffer.ReadInt32(ref offset);
		if (num == -1)
		{
			return null;
		}
		return new GClass766
		{
			StateName = (EPlayerState)num
		};
	}
}
