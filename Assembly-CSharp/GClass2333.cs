using System;
using EFT;

// Token: 0x02001270 RID: 4720
public abstract class GClass2333
{
	// Token: 0x0600967B RID: 38523 RVA: 0x001DBF59 File Offset: 0x001DA159
	public static EPlayerSide ToPlayerSide(this EChatMemberSide side)
	{
		switch (side)
		{
		case EChatMemberSide.Usec:
			return EPlayerSide.Usec;
		case EChatMemberSide.Bear:
			return EPlayerSide.Bear;
		case EChatMemberSide.Savage:
			return EPlayerSide.Bear;
		}
		throw new ArgumentOutOfRangeException("side", side, null);
	}
}
