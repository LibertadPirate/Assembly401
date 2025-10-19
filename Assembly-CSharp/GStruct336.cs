using System;
using Unity.Jobs;

// Token: 0x0200178E RID: 6030
public struct GStruct336 : IJobParallelFor
{
	// Token: 0x0600BE04 RID: 48644 RVA: 0x005340BC File Offset: 0x005322BC
	public void Execute(int i)
	{
		GStruct336.Models[i].CommandsCount = 0;
		for (int j = 0; j < GStruct336.Count; j++)
		{
			if (GStruct336.Exists[i, j])
			{
				for (int k = 0; k < GStruct336.Messages[i, j].Count; k++)
				{
					GStruct336.Models[i].Commands[GStruct336.Models[i].CommandsCount] = GStruct336.Messages[i, j][k];
					GStruct341[] models = GStruct336.Models;
					models[i].CommandsCount = models[i].CommandsCount + 1;
				}
			}
		}
	}

	// Token: 0x0400978D RID: 38797
	[NonSerialized]
	public const int Int_0 = 256;

	// Token: 0x0400978E RID: 38798
	[NonSerialized]
	public const int Int_1 = 1024;

	// Token: 0x0400978F RID: 38799
	public static int Count;

	// Token: 0x04009790 RID: 38800
	public static bool[,] Exists = new bool[256, 1024];

	// Token: 0x04009791 RID: 38801
	public static GClass2900[,] Messages = new GClass2900[256, 1024];

	// Token: 0x04009792 RID: 38802
	public static GStruct341[] Models = new GStruct341[256];
}
