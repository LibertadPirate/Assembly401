using System;
using BitPacking;
using UnityEngine;

// Token: 0x02001816 RID: 6166
public abstract class GClass2999
{
	// Token: 0x0600C1D9 RID: 49625 RVA: 0x00540DE8 File Offset: 0x0053EFE8
	public static void Serialize(this ISerializer stream, ref GStruct375 packet)
	{
		stream.Serialize(ref packet.HasThrowData);
		if (packet.HasThrowData)
		{
			Vector3 eulerAngles = packet.ThrowGrenadeRotation.eulerAngles;
			stream.Serialize(ref eulerAngles);
			if (stream.StreamMode == EBitStreamMode.Reading)
			{
				packet.ThrowGrenadeRotation = Quaternion.Euler(eulerAngles);
			}
			stream.Serialize(ref packet.ThrowGreanadePosition);
			stream.Serialize(ref packet.ThrowForce);
			stream.Serialize(ref packet.LowThrow);
		}
	}
}
