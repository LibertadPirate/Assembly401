using System;
using EFT;

// Token: 0x02001233 RID: 4659
public abstract class SceneResourceKeyAbstractClass
{
	// Token: 0x04007A73 RID: 31347
	public static readonly ResourceKey EftMainScene = new ResourceKey
	{
		path = "assets/scenes/eftmainscene.bundle",
		rcid = "EftMainScene"
	};

	// Token: 0x04007A74 RID: 31348
	public static readonly ResourceKey ArenMainScene = new ResourceKey
	{
		path = "assets/scenes/arenmainscene.bundle",
		rcid = "ArenaMainScene"
	};

	// Token: 0x04007A75 RID: 31349
	public static readonly ResourceKey EmptyScene = new ResourceKey
	{
		path = "assets/commonassets/scenes/emptyscene.bundle",
		rcid = "EmptyScene"
	};

	// Token: 0x04007A76 RID: 31350
	public static readonly ResourceKey CommonUIScene = new ResourceKey
	{
		path = "assets/scenes/ui/commonuiscene.bundle",
		rcid = "CommonUIScene"
	};

	// Token: 0x04007A77 RID: 31351
	public static readonly ResourceKey EnvironmentUIScene = new ResourceKey
	{
		path = "assets/scenes/ui/environmentuiscene.bundle",
		rcid = "EnvironmentUIScene"
	};

	// Token: 0x04007A78 RID: 31352
	public static readonly ResourceKey LoginUIScene = new ResourceKey
	{
		path = "assets/scenes/ui/loginuiscene.bundle",
		rcid = "LoginUIScene"
	};

	// Token: 0x04007A79 RID: 31353
	public static readonly ResourceKey MenuUIScene = new ResourceKey
	{
		path = "assets/scenes/ui/menuuiscene.bundle",
		rcid = "MenuUIScene"
	};

	// Token: 0x04007A7A RID: 31354
	public static readonly ResourceKey SessionEndUIScene = new ResourceKey
	{
		path = "assets/scenes/ui/sessionenduiscene.bundle",
		rcid = "SessionEndUIScene"
	};

	// Token: 0x04007A7B RID: 31355
	public static readonly ResourceKey GameUIScene = new ResourceKey
	{
		path = "assets/scenes/ui/gameuiscene.bundle",
		rcid = "GameUIScene"
	};

	// Token: 0x04007A7C RID: 31356
	public static readonly ResourceKey PreloaderUIScene = new ResourceKey
	{
		path = "assets/scenes/ui/preloaderuiscene.bundle",
		rcid = "PreloaderUIScene"
	};

	// Token: 0x04007A7D RID: 31357
	public static readonly ResourceKey HideoutScenesPreset = new ResourceKey
	{
		path = "assets/content/locations/_presets/bunker.scenespreset.bundle"
	};

	// Token: 0x04007A7E RID: 31358
	public const string HideoutSceneName = "bunker_2";

	// Token: 0x04007A7F RID: 31359
	public static readonly ResourceKey DissonanceSetupScene = new ResourceKey
	{
		path = "assets/dissonance/integrations/eft/dissonancesetup.bundle",
		rcid = "DissonanceSetup"
	};
}
