using System;
using EFT.InputSystem;

// Token: 0x02001370 RID: 4976
public abstract class GClass2405
{
	// Token: 0x06009F58 RID: 40792 RVA: 0x001E1F52 File Offset: 0x001E0152
	public static void UpdateMouseAxisUpdateType(int type)
	{
		GClass2405.MouseAxisUpdateType_0 = (MouseAxisUpdateType)type;
	}

	// Token: 0x06009F59 RID: 40793 RVA: 0x004DEA3C File Offset: 0x004DCC3C
	public static GInterface241 GetAxisUpdater(string axisName)
	{
		if (GClass2405.MouseAxisUpdateType_0 == MouseAxisUpdateType.InputMethod)
		{
			return GClass2404.GetUpdater(axisName);
		}
		for (int i = 0; i < GClass2405.String_0.Length; i++)
		{
			if (GClass2405.String_0[i] == axisName)
			{
				return GClass2414.GetUpdater(i);
			}
		}
		return GClass2404.GetUpdater(axisName);
	}

	// Token: 0x04008144 RID: 33092
	[NonSerialized]
	public static string[] String_0 = new string[]
	{
		"Mouse X",
		"Mouse Y"
	};

	// Token: 0x04008145 RID: 33093
	[NonSerialized]
	public static MouseAxisUpdateType MouseAxisUpdateType_0 = MouseAxisUpdateType.InputMethod;
}
