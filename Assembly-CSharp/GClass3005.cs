using System;
using EFT;

// Token: 0x0200181C RID: 6172
public abstract class GClass3005
{
	// Token: 0x0600C1DF RID: 49631 RVA: 0x005410E4 File Offset: 0x0053F2E4
	public static void Serialize(this ISerializer stream, ref GStruct377 hitInfo)
	{
		stream.Serialize<EBodyPart>(ref hitInfo.BodyPart);
		stream.Serialize<EDamageType>(ref hitInfo.DamageType);
		stream.Serialize(ref hitInfo.Damage);
		if (hitInfo.DamageType == EDamageType.Melee)
		{
			stream.Serialize(ref hitInfo.HitPoint);
			stream.Serialize(ref hitInfo.DamagerPlayerProfileID, new uint?(1600U));
			stream.Serialize(ref hitInfo.HitNormal);
		}
	}
}
