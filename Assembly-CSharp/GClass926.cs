using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI.WeaponModding;
using UnityEngine;

// Token: 0x020007A8 RID: 1960
public class GClass926 : GClass924<Item, GClass929>
{
	// Token: 0x17000A38 RID: 2616
	// (get) Token: 0x0600416A RID: 16746 RVA: 0x001A32D3 File Offset: 0x001A14D3
	public override string Folder
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x0600416B RID: 16747 RVA: 0x001A32DA File Offset: 0x001A14DA
	public GClass926(IEasyAssets easyAssets, PoolManagerClass objectsFactory)
	{
		this.IEasyAssets = easyAssets;
		this.PoolManagerClass = objectsFactory;
	}

	// Token: 0x0600416C RID: 16748 RVA: 0x0036FC08 File Offset: 0x0036DE08
	public GClass929 GetItemIcon(Item item, in XYCellSizeStruct size, bool forcedGeneration = false)
	{
		int itemHash = GClass928.GetItemHash(item);
		GClass929 gclass;
		bool flag = base.method_7(itemHash, out gclass);
		if (!forcedGeneration && flag && (GClass2340.InRaid || !gclass.IsGeneratedInRaid))
		{
			return gclass;
		}
		gclass = new GClass929(itemHash)
		{
			IsGeneratedInRaid = GClass2340.InRaid
		};
		string iconPath;
		if (!forcedGeneration && base.method_8(itemHash, out iconPath))
		{
			base.method_6(gclass, iconPath, size).HandleExceptions();
			return gclass;
		}
		base.method_1(gclass, item, size, true, true).HandleExceptions();
		return gclass;
	}

	// Token: 0x0600416D RID: 16749 RVA: 0x001A32F0 File Offset: 0x001A14F0
	public override void PoseModelByPivot(GameObject model, Camera camera, float cameraAspect, PreviewPivot.IconSettings settings)
	{
		model.transform.rotation = settings.rotation;
		GClass926.CenterByBounds(model, camera, cameraAspect, settings);
	}

	// Token: 0x0600416E RID: 16750 RVA: 0x0036FC8C File Offset: 0x0036DE8C
	public override void PoseModelByBounds(GameObject model, Camera camera, in Bounds bounds)
	{
		Bounds bounds2 = bounds;
		camera.orthographicSize = bounds2.extents.y;
	}

	// Token: 0x0600416F RID: 16751 RVA: 0x0036FCB4 File Offset: 0x0036DEB4
	public static void CenterByBounds(GameObject model, Camera camera, float cameraAspect, PreviewPivot.IconSettings iconSettings)
	{
		Bounds bounds = WeaponPreview.GetBounds(model);
		camera.orthographic = true;
		float num = bounds.extents.x / bounds.extents.y;
		Vector3 vector = model.transform.position;
		vector -= bounds.center;
		Vector3 vector2 = new Vector3(vector.x, vector.y + camera.transform.position.y, vector.z);
		if (iconSettings.hasOffset)
		{
			vector2 += iconSettings.position;
		}
		model.transform.position = vector2;
		if (num > cameraAspect)
		{
			camera.orthographicSize = bounds.extents.x / cameraAspect / iconSettings.boundsScale;
			return;
		}
		camera.orthographicSize = bounds.extents.y / iconSettings.boundsScale;
	}

	// Token: 0x06004170 RID: 16752 RVA: 0x0036FD88 File Offset: 0x0036DF88
	public Task<bool> method_11(GameObject obj)
	{
		GClass926.Struct126 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.obj = obj;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass926.Struct126>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004171 RID: 16753 RVA: 0x0036FDCC File Offset: 0x0036DFCC
	public Task method_12(GameObject obj)
	{
		GClass926.Struct127 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.obj = obj;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass926.Struct127>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004172 RID: 16754 RVA: 0x0036FE10 File Offset: 0x0036E010
	public override Task<GClass924<Item, GClass929>.RenderModelResult> RenderModel(Item item, GClass924<Item, GClass929>.SpriteFactory spriteFactory)
	{
		GClass926.Struct125 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass924<Item, GClass929>.RenderModelResult>.Create();
		@struct.gclass926_0 = this;
		@struct.item = item;
		@struct.spriteFactory = spriteFactory;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass926.Struct125>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x040034F8 RID: 13560
	[NonSerialized]
	public IEasyAssets IEasyAssets;

	// Token: 0x040034F9 RID: 13561
	[NonSerialized]
	public PoolManagerClass PoolManagerClass;

	// Token: 0x040034FA RID: 13562
	[NonSerialized]
	public static int Int_3;

	// Token: 0x040034FB RID: 13563
	[NonSerialized]
	public static float Float_0;

	// Token: 0x020024E3 RID: 9443
	public struct Struct124
	{
		// Token: 0x17002D94 RID: 11668
		// (get) Token: 0x060115B1 RID: 71089 RVA: 0x00234619 File Offset: 0x00232819
		public readonly Texture2D Tex2d { get; }

		// Token: 0x17002D95 RID: 11669
		// (get) Token: 0x060115B2 RID: 71090 RVA: 0x00234621 File Offset: 0x00232821
		// (set) Token: 0x060115B3 RID: 71091 RVA: 0x00234629 File Offset: 0x00232829
		public int RequestsCount { readonly get; set; }

		// Token: 0x060115B4 RID: 71092 RVA: 0x00234632 File Offset: 0x00232832
		public Struct124(Texture2D tex2d)
		{
			this.Tex2d = tex2d;
			this.RequestsCount = 0;
		}

		// Token: 0x060115B5 RID: 71093 RVA: 0x0065B158 File Offset: 0x00659358
		public GClass926.Struct124 IncRequestCount()
		{
			return new GClass926.Struct124(this.Tex2d)
			{
				RequestsCount = this.RequestsCount + 1
			};
		}

		// Token: 0x0400DA11 RID: 55825
		[CompilerGenerated]
		[NonSerialized]
		public Texture2D Texture2D_0;

		// Token: 0x0400DA12 RID: 55826
		[CompilerGenerated]
		[NonSerialized]
		public int Int_0;
	}

	// Token: 0x020024E4 RID: 9444
	[CompilerGenerated]
	[Serializable]
	public class Class573
	{
		// Token: 0x060115B8 RID: 71096 RVA: 0x00234656 File Offset: 0x00232856
		public string method_0(Item x)
		{
			return x.Prefab.path;
		}

		// Token: 0x0400DA13 RID: 55827
		public static readonly GClass926.Class573 class573_0 = new GClass926.Class573();

		// Token: 0x0400DA14 RID: 55828
		public static Func<Item, string> func_0;
	}
}
