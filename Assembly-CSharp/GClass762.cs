using System;
using Comfort.Common;

// Token: 0x0200060B RID: 1547
public class GClass762 : GClass761
{
	// Token: 0x060033F4 RID: 13300 RVA: 0x0033DE60 File Offset: 0x0033C060
	public override int WriteToBuffer(byte[] buffer, int offset = 0)
	{
		int num = offset;
		offset += base.WriteToBuffer(buffer, offset);
		offset += buffer.Write(this.AnimatorParams.Length, offset);
		for (int i = 0; i < this.AnimatorParams.Length; i++)
		{
			offset += this.AnimatorParams[i].WriteToBuffer(buffer, offset);
		}
		offset += buffer.Write(this.StateHash, offset);
		return offset - num;
	}

	// Token: 0x060033F5 RID: 13301 RVA: 0x0033DED4 File Offset: 0x0033C0D4
	public override void ReadFromBuffer(byte[] buffer, ref int offset)
	{
		base.ReadFromBuffer(buffer, ref offset);
		int num = buffer.ReadInt32(ref offset);
		this.AnimatorParams = new GStruct38[num];
		for (int i = 0; i < num; i++)
		{
			this.AnimatorParams[i].ReadFromBuffer(buffer, ref offset);
		}
		this.StateHash = buffer.ReadInt32(ref offset);
	}

	// Token: 0x04002852 RID: 10322
	public GStruct38[] AnimatorParams;

	// Token: 0x04002853 RID: 10323
	public int StateHash;
}
