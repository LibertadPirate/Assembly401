using System;

// Token: 0x02000AE5 RID: 2789
public struct GStruct106
{
	// Token: 0x17000CEE RID: 3310
	// (get) Token: 0x06005949 RID: 22857 RVA: 0x003EC5A0 File Offset: 0x003EA7A0
	public static GStruct106 NoPath
	{
		get
		{
			return new GStruct106
			{
				RemainingEnergy = 0f,
				TotalThickness = float.MaxValue,
				PathPotentiallyValid = false
			};
		}
	}

	// Token: 0x17000CEF RID: 3311
	// (get) Token: 0x0600594A RID: 22858 RVA: 0x003EC5D8 File Offset: 0x003EA7D8
	public static GStruct106 ClearPath
	{
		get
		{
			return new GStruct106
			{
				RemainingEnergy = 1f,
				TotalThickness = 0f,
				PathPotentiallyValid = true
			};
		}
	}

	// Token: 0x04004EEF RID: 20207
	public float RemainingEnergy;

	// Token: 0x04004EF0 RID: 20208
	public float TotalThickness;

	// Token: 0x04004EF1 RID: 20209
	public bool PathPotentiallyValid;
}
