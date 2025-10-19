using System;
using BitPacking;

// Token: 0x020010FE RID: 4350
public struct GStruct242
{
	// Token: 0x06008736 RID: 34614 RVA: 0x0048EC58 File Offset: 0x0048CE58
	public static void Serialize(ISerializer stream, ref GStruct242 tacticalComboStatus)
	{
		stream.SerializeLimitedString(ref tacticalComboStatus.Id, ' ', 'z', BitPackingTag.SightModeStatusId, new uint?(1600U));
		stream.SerializeLimitedInt32(ref tacticalComboStatus.SelectedMode, 0, 7, BitPackingTag.SelectedMode0);
		stream.SerializeLimitedInt32(ref tacticalComboStatus.ScopeIndexInsideSight, 0, 7, BitPackingTag.ScopeIndexInsideSight0);
		stream.SerializeLimitedInt32(ref tacticalComboStatus.ScopeCalibrationIndex, 0, 20, BitPackingTag.ScopeCalibrationIndex0);
	}

	// Token: 0x040070DA RID: 28890
	public string Id;

	// Token: 0x040070DB RID: 28891
	public int SelectedMode;

	// Token: 0x040070DC RID: 28892
	public int ScopeIndexInsideSight;

	// Token: 0x040070DD RID: 28893
	public int ScopeCalibrationIndex;
}
