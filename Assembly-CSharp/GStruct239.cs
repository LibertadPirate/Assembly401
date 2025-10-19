using System;
using BitPacking;

// Token: 0x020010FB RID: 4347
public struct GStruct239
{
	// Token: 0x06008732 RID: 34610 RVA: 0x0048EB30 File Offset: 0x0048CD30
	public static void Serialize(ISerializer stream, ref GStruct239 tacticalComboStatus)
	{
		stream.SerializeLimitedString(ref tacticalComboStatus.Id, ' ', 'z', BitPackingTag.TacticalComboStatusId, new uint?(1600U));
		stream.Serialize(ref tacticalComboStatus.IsActive);
		stream.SerializeLimitedInt32(ref tacticalComboStatus.SelectedMode, 0, 7, BitPackingTag.SelectedMode);
		stream.SerializeLimitedInt32(ref tacticalComboStatus.ScopeCalibrationIndex, 0, 20, BitPackingTag.ScopeCalibrationIndex);
	}

	// Token: 0x06008733 RID: 34611 RVA: 0x0048EB90 File Offset: 0x0048CD90
	public override string ToString()
	{
		return string.Format("Id: {0}, IsActive: {1}, SelectedMode: {2}, ScopeCalibrationIndex: {3}", new object[]
		{
			this.Id,
			this.IsActive,
			this.SelectedMode,
			this.ScopeCalibrationIndex
		});
	}

	// Token: 0x040070D1 RID: 28881
	public string Id;

	// Token: 0x040070D2 RID: 28882
	public bool IsActive;

	// Token: 0x040070D3 RID: 28883
	public int SelectedMode;

	// Token: 0x040070D4 RID: 28884
	public int ScopeCalibrationIndex;
}
