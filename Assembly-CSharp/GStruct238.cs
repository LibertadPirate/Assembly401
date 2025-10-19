using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BitPacking;

// Token: 0x020010FA RID: 4346
public struct GStruct238
{
	// Token: 0x06008730 RID: 34608 RVA: 0x0048EA44 File Offset: 0x0048CC44
	public static void Serialize(ISerializer stream, ref GStruct238 packet)
	{
		stream.Serialize(ref packet.ToggleTacticalCombo);
		if (packet.ToggleTacticalCombo)
		{
			int num = (stream.StreamMode == EBitStreamMode.Writing) ? packet.TacticalComboStatuses.Length : 0;
			stream.SerializeLimitedInt32(ref num, 0, 7, BitPackingTag.ToggleTacticalComboPacket0);
			if (stream.StreamMode == EBitStreamMode.Reading)
			{
				packet.TacticalComboStatuses = new GStruct239[num];
			}
			for (int i = 0; i < num; i++)
			{
				GStruct239.Serialize(stream, ref packet.TacticalComboStatuses[i]);
			}
		}
	}

	// Token: 0x06008731 RID: 34609 RVA: 0x0048EABC File Offset: 0x0048CCBC
	public override string ToString()
	{
		string format = "ToggleTacticalCombo: {0}, TacticalComboStatuses: {1}";
		object arg = this.ToggleTacticalCombo;
		object arg2;
		if (this.TacticalComboStatuses != null && this.TacticalComboStatuses.Length != 0)
		{
			arg2 = string.Join(", ", this.TacticalComboStatuses.Select(new Func<GStruct239, string>(GStruct238.Class1381.class1381_0.method_0)).ToArray<string>());
		}
		else
		{
			arg2 = "empty";
		}
		return string.Format(format, arg, arg2);
	}

	// Token: 0x040070CF RID: 28879
	public bool ToggleTacticalCombo;

	// Token: 0x040070D0 RID: 28880
	public GStruct239[] TacticalComboStatuses;

	// Token: 0x020029F9 RID: 10745
	[CompilerGenerated]
	[Serializable]
	public class Class1381
	{
		// Token: 0x06012841 RID: 75841 RVA: 0x002417B5 File Offset: 0x0023F9B5
		public string method_0(GStruct239 x)
		{
			return x.ToString();
		}

		// Token: 0x0400EF4C RID: 61260
		public static readonly GStruct238.Class1381 class1381_0 = new GStruct238.Class1381();

		// Token: 0x0400EF4D RID: 61261
		public static Func<GStruct239, string> func_0;
	}
}
