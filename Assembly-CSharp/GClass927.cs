using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using PlayerIcons;
using UnityEngine;

// Token: 0x02001340 RID: 4928
public class GClass927 : GClass924<GClass932, GClass929>
{
	// Token: 0x17001765 RID: 5989
	// (get) Token: 0x06009E22 RID: 40482 RVA: 0x001E10F7 File Offset: 0x001DF2F7
	public override string Folder
	{
		get
		{
			return "PlayerIcons";
		}
	}

	// Token: 0x17001766 RID: 5990
	// (get) Token: 0x06009E23 RID: 40483 RVA: 0x001E10FE File Offset: 0x001DF2FE
	public override string IconCameraName
	{
		get
		{
			return "PlayerIconCreator/PlayerIconCamera";
		}
	}

	// Token: 0x17001767 RID: 5991
	// (get) Token: 0x06009E24 RID: 40484 RVA: 0x001E1105 File Offset: 0x001DF305
	public override GInterface40 ShaderReplacer { get; } = new GClass923();

	// Token: 0x06009E25 RID: 40485 RVA: 0x004DC980 File Offset: 0x004DAB80
	public GClass927()
	{
		this.PlayerIconCreatorSettings_0 = Resources.Load<PlayerIconCreatorSettings>("PlayerIconCreatorSettings");
		this.SonicInfoClass = new SonicInfoClass(this.PlayerIconCreatorSettings_0);
	}

	// Token: 0x06009E26 RID: 40486 RVA: 0x004DC9D8 File Offset: 0x004DABD8
	public GClass929 GetIcon(GClass932 iconRequest)
	{
		XYCellSizeStruct textureSize = new XYCellSizeStruct((int)this.PlayerIconCreatorSettings_0.textureSize.x, (int)this.PlayerIconCreatorSettings_0.textureSize.y);
		return this.method_11(iconRequest, textureSize);
	}

	// Token: 0x06009E27 RID: 40487 RVA: 0x004DCA18 File Offset: 0x004DAC18
	public GClass929 method_11(GClass932 iconRequest, XYCellSizeStruct textureSize)
	{
		int hash = iconRequest.hash;
		GClass929 gclass;
		if (base.method_7(hash, out gclass))
		{
			return gclass;
		}
		gclass = new GClass929(hash);
		string iconPath;
		if (base.method_8(hash, out iconPath))
		{
			base.method_6(gclass, iconPath, textureSize).HandleExceptions();
			return gclass;
		}
		base.method_1(gclass, iconRequest, textureSize, true, false).HandleExceptions();
		return gclass;
	}

	// Token: 0x06009E28 RID: 40488 RVA: 0x004DCA6C File Offset: 0x004DAC6C
	public override Task<GClass924<GClass932, GClass929>.RenderModelResult> RenderModel(GClass932 iconRequest, GClass924<GClass932, GClass929>.SpriteFactory spriteFactory)
	{
		GClass927.Struct598 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass924<GClass932, GClass929>.RenderModelResult>.Create();
		@struct.gclass927_0 = this;
		@struct.iconRequest = iconRequest;
		@struct.spriteFactory = spriteFactory;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass927.Struct598>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009E29 RID: 40489 RVA: 0x004DCAC0 File Offset: 0x004DACC0
	public Task method_12(GClass932 iconRequest)
	{
		GClass927.Struct599 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass927_0 = this;
		@struct.iconRequest = iconRequest;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass927.Struct599>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009E2A RID: 40490 RVA: 0x004DCB0C File Offset: 0x004DAD0C
	public Task<GameObject> method_13(GClass932 iconRequest)
	{
		GClass927.Struct597 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GameObject>.Create();
		@struct.gclass927_0 = this;
		@struct.iconRequest = iconRequest;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass927.Struct597>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009E2B RID: 40491 RVA: 0x001E110D File Offset: 0x001DF30D
	public void method_14()
	{
		this.Gclass1041_0.DisposeBody();
		this.Bool_2 = false;
		this.Gclass931_0.Restore();
	}

	// Token: 0x06009E2C RID: 40492 RVA: 0x004DCB58 File Offset: 0x004DAD58
	public override void PoseModelByBounds(GameObject model, Camera camera, in Bounds bounds)
	{
		model.transform.localPosition = this.PlayerIconCreatorSettings_0.LocalPosition;
		model.transform.rotation = this.PlayerIconCreatorSettings_0.Rotation;
		camera.orthographic = this.PlayerIconCreatorSettings_0.isOrthographic;
		camera.orthographicSize = this.PlayerIconCreatorSettings_0.orthographicSize;
		camera.fieldOfView = this.PlayerIconCreatorSettings_0.fieldOfView;
		camera.nearClipPlane = this.PlayerIconCreatorSettings_0.nearClipPlane;
		camera.farClipPlane = this.PlayerIconCreatorSettings_0.farClipPlane;
		camera.renderingPath = this.PlayerIconCreatorSettings_0.RenderingPath;
	}

	// Token: 0x06009E2D RID: 40493 RVA: 0x001E112C File Offset: 0x001DF32C
	public override void PoseModelByPivot(GameObject model, Camera camera, float cameraAspect, PreviewPivot.IconSettings settings)
	{
	}

	// Token: 0x0400808B RID: 32907
	[NonSerialized]
	public GClass1041 Gclass1041_0 = new GClass1041();

	// Token: 0x0400808C RID: 32908
	[NonSerialized]
	public Queue<int> Queue_0 = new Queue<int>();

	// Token: 0x0400808D RID: 32909
	[NonSerialized]
	public SonicInfoClass SonicInfoClass;

	// Token: 0x0400808E RID: 32910
	[NonSerialized]
	public PlayerIconCreatorSettings PlayerIconCreatorSettings_0;

	// Token: 0x0400808F RID: 32911
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04008090 RID: 32912
	[CompilerGenerated]
	[NonSerialized]
	public GInterface40 Ginterface40_1;
}
