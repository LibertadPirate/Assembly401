using System;
using BitPacking;

// Token: 0x02001814 RID: 6164
public abstract class GClass2997
{
	// Token: 0x0600C1D5 RID: 49621 RVA: 0x001F8994 File Offset: 0x001F6B94
	public static void Serialize(this ISerializer stream, ref GStruct383 current)
	{
		stream.Serialize(ref current.HasPhrase);
		if (current.HasPhrase)
		{
			stream.Serialize<EPhraseTrigger>(ref current.PhraseCommand);
			stream.SerializeLimitedInt32(ref current.PhraseId, 0, 255, BitPackingTag.PhraseCommandPacket1);
		}
	}

	// Token: 0x040099D0 RID: 39376
	[NonSerialized]
	public const int Int_0 = 255;
}
