using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x020007A0 RID: 1952
public class GClass925 : GClass924<GClass3677, GClass3685>
{
	// Token: 0x17000A2C RID: 2604
	// (get) Token: 0x0600412F RID: 16687 RVA: 0x001A305C File Offset: 0x001A125C
	public override string Folder
	{
		get
		{
			return "Clothing";
		}
	}

	// Token: 0x06004130 RID: 16688 RVA: 0x001A3063 File Offset: 0x001A1263
	public GClass925(IEasyAssets easyAssets)
	{
		this.IEasyAssets = easyAssets;
	}

	// Token: 0x06004131 RID: 16689 RVA: 0x0036F2F0 File Offset: 0x0036D4F0
	public void Begin()
	{
		this.GameObject_0 = new GameObject("Preview GO")
		{
			layer = LayerMaskClass.WeaponPreview
		};
		this.GameObject_0.transform.SetPositionAndRotation(new Vector3(0f, -1.4f, 2f), Quaternion.Euler(new Vector3(-90f, 151f, 0f)));
		this.MeshFilter_0 = this.GameObject_0.AddComponent<MeshFilter>();
		this.MeshRenderer_0 = this.GameObject_0.AddComponent<MeshRenderer>();
	}

	// Token: 0x06004132 RID: 16690 RVA: 0x001A3072 File Offset: 0x001A1272
	public void End()
	{
		if (this.GameObject_0 == null)
		{
			return;
		}
		UnityEngine.Object.Destroy(this.GameObject_0);
		this.GameObject_0 = null;
		this.MeshRenderer_0 = null;
		this.MeshFilter_0 = null;
	}

	// Token: 0x06004133 RID: 16691 RVA: 0x0036F378 File Offset: 0x0036D578
	public GClass3685 GetIcon(GClass3677 clothing, XYCellSizeStruct textureSize)
	{
		int clothingHash = GClass928.GetClothingHash(clothing);
		GClass3685 gclass;
		if (base.method_7(clothingHash, out gclass))
		{
			return gclass;
		}
		gclass = new GClass3685(clothingHash);
		string iconPath;
		if (base.method_8(clothingHash, out iconPath))
		{
			base.method_6(gclass, iconPath, textureSize).HandleExceptions();
			return gclass;
		}
		base.method_1(gclass, clothing, textureSize, true, false).HandleExceptions();
		return gclass;
	}

	// Token: 0x06004134 RID: 16692 RVA: 0x0036F3CC File Offset: 0x0036D5CC
	public override Task<GClass924<GClass3677, GClass3685>.RenderModelResult> RenderModel(GClass3677 clothing, GClass924<GClass3677, GClass3685>.SpriteFactory spriteFactory)
	{
		GClass925.Struct114 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass924<GClass3677, GClass3685>.RenderModelResult>.Create();
		@struct.gclass925_0 = this;
		@struct.clothing = clothing;
		@struct.spriteFactory = spriteFactory;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass925.Struct114>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004135 RID: 16693 RVA: 0x001A30A3 File Offset: 0x001A12A3
	public override void PoseModelByPivot(GameObject model, Camera camera, float cameraAspect, PreviewPivot.IconSettings settings)
	{
		model.transform.rotation = settings.rotation;
		model.transform.localPosition = settings.position;
	}

	// Token: 0x06004136 RID: 16694 RVA: 0x0036F420 File Offset: 0x0036D620
	public override void PoseModelByBounds(GameObject model, Camera camera, in Bounds bounds)
	{
		model.transform.rotation = GClass925.Quaternion_0;
		Quaternion quaternion_ = GClass925.Quaternion_0;
		Bounds bounds2 = bounds;
		Vector3 center = quaternion_ * bounds2.center;
		Quaternion quaternion_2 = GClass925.Quaternion_0;
		bounds2 = bounds;
		Bounds bounds3 = new Bounds(center, quaternion_2 * bounds2.size);
		model.transform.localPosition = new Vector3(-bounds3.center.x - 0.05f, -bounds3.center.y - bounds3.extents.y + camera.orthographicSize + 0.03f, 3f);
	}

	// Token: 0x06004137 RID: 16695 RVA: 0x001A30C9 File Offset: 0x001A12C9
	public override Bounds GetBounds(GameObject model)
	{
		return model.GetComponent<MeshFilter>().sharedMesh.bounds;
	}

	// Token: 0x040034D8 RID: 13528
	[NonSerialized]
	public const float Float_0 = 0.05f;

	// Token: 0x040034D9 RID: 13529
	[NonSerialized]
	public const float Float_1 = 0.03f;

	// Token: 0x040034DA RID: 13530
	[NonSerialized]
	public const float Float_2 = 3f;

	// Token: 0x040034DB RID: 13531
	[NonSerialized]
	public static Quaternion Quaternion_0 = new Quaternion(0.1227878f, -0.6963643f, -0.6963643f, -0.1227878f);

	// Token: 0x040034DC RID: 13532
	[NonSerialized]
	public IEasyAssets IEasyAssets;

	// Token: 0x040034DD RID: 13533
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x040034DE RID: 13534
	[NonSerialized]
	public MeshFilter MeshFilter_0;

	// Token: 0x040034DF RID: 13535
	[NonSerialized]
	public MeshRenderer MeshRenderer_0;

	// Token: 0x040034E0 RID: 13536
	[NonSerialized]
	public bool Bool_2;
}
