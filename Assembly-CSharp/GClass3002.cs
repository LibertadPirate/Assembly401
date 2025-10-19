using System;

// Token: 0x02001819 RID: 6169
public abstract class GClass3002
{
	// Token: 0x0600C1DC RID: 49628 RVA: 0x001F89CA File Offset: 0x001F6BCA
	public static void Serialize(this ISerializer stream, ref GStruct369 current)
	{
		stream.Serialize<EBodyPartColliderType>(ref current.BodyPartColliderType);
		stream.Serialize(ref current.Direction);
		stream.Serialize(ref current.Point);
		stream.Serialize(ref current.Force);
		stream.Serialize(ref current.OverallVelocity);
	}
}
