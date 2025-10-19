using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020007A9 RID: 1961
public class GClass931
{
	// Token: 0x06004173 RID: 16755 RVA: 0x0036FE64 File Offset: 0x0036E064
	public Task Prepare()
	{
		GClass931.Struct129 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass931.Struct129>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004174 RID: 16756 RVA: 0x001A330E File Offset: 0x001A150E
	public void Restore()
	{
		if (Interlocked.Decrement(ref GClass931.Int_0) == 0)
		{
			GameGraphicsClass.RestoreMemoryBudget();
			GClass931.Float_0 = 0f;
			if (CameraClass.Exist)
			{
				CameraClass.Instance.IncreaseStreamingMipMapBias(-2f);
			}
		}
	}

	// Token: 0x06004175 RID: 16757 RVA: 0x0036FEA0 File Offset: 0x0036E0A0
	public Task<bool> RequestMipZeroFast(GameObject obj)
	{
		GClass931.Struct131 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.gclass931_0 = this;
		@struct.obj = obj;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass931.Struct131>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004176 RID: 16758 RVA: 0x0036FEEC File Offset: 0x0036E0EC
	public Task<bool> RequestMipZero(GameObject obj)
	{
		GClass931.Struct130 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.gclass931_0 = this;
		@struct.obj = obj;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass931.Struct130>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004177 RID: 16759 RVA: 0x0036FF38 File Offset: 0x0036E138
	public void method_0(GameObject obj)
	{
		MeshRenderer[] componentsInChildren = obj.GetComponentsInChildren<MeshRenderer>();
		GClass931.List_0.Clear();
		GClass931.List_3.Clear();
		foreach (MeshRenderer renderer in componentsInChildren)
		{
			GClass931.List_1.Clear();
			GClass931.List_2.Clear();
			renderer.GetSharedMaterials(GClass931.List_1);
			foreach (Material material in GClass931.List_1)
			{
				if (!(material == null))
				{
					material.GetTexturePropertyNames(GClass931.List_2);
					foreach (string name in GClass931.List_2)
					{
						Texture texture = material.GetTexture(name);
						if (!(texture == null))
						{
							Texture2D texture2D = texture as Texture2D;
							if (texture2D != null && texture.dimension == TextureDimension.Tex2D)
							{
								string name2 = texture2D.name;
								if (!GClass931.List_3.Contains(name2) && texture2D != null)
								{
									texture2D.requestedMipmapLevel = 0;
									texture2D.minimumMipmapLevel = 0;
									GClass931.List_0.Add(new GClass931.Struct128
									{
										tex2d = texture2D,
										requestsCount = 0,
										loggedError = false
									});
									GClass931.List_3.Add(name2);
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06004178 RID: 16760 RVA: 0x003700E4 File Offset: 0x0036E2E4
	public Task ResetRequestedMip(GameObject obj)
	{
		GClass931.Struct132 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.obj = obj;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass931.Struct132>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x040034FC RID: 13564
	[NonSerialized]
	public static float Float_0;

	// Token: 0x040034FD RID: 13565
	[NonSerialized]
	public static int Int_0;

	// Token: 0x040034FE RID: 13566
	[NonSerialized]
	public static List<GClass931.Struct128> List_0 = new List<GClass931.Struct128>();

	// Token: 0x040034FF RID: 13567
	[NonSerialized]
	public static List<Material> List_1 = new List<Material>();

	// Token: 0x04003500 RID: 13568
	[NonSerialized]
	public static List<string> List_2 = new List<string>();

	// Token: 0x04003501 RID: 13569
	[NonSerialized]
	public static List<string> List_3 = new List<string>();

	// Token: 0x020024E8 RID: 9448
	public struct Struct128
	{
		// Token: 0x0400DA33 RID: 55859
		public Texture2D tex2d;

		// Token: 0x0400DA34 RID: 55860
		public int requestsCount;

		// Token: 0x0400DA35 RID: 55861
		public bool loggedError;
	}
}
