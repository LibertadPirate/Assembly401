using System;
using System.Runtime.CompilerServices;
using EFT.Settings.Graphics;

// Token: 0x0200132A RID: 4906
public class GClass1074 : GClass1071<GraphicsSettingsClass>
{
	// Token: 0x06009D8E RID: 40334 RVA: 0x001E0977 File Offset: 0x001DEB77
	public GClass1074(CameraClass manager)
	{
		this.CameraClass = manager;
	}

	// Token: 0x06009D8F RID: 40335 RVA: 0x001E0986 File Offset: 0x001DEB86
	public override GraphicsSettingsClass SettingsGroupFactory()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06009D90 RID: 40336 RVA: 0x004DA294 File Offset: 0x004D8494
	public override void CreateBindings()
	{
		base.method_0<GStruct293>(this.Gparam_0.DisplaySettings, new Action<GStruct293>(this.method_3));
		base.method_0<float>(this.Gparam_0.OverallVisibility, new Action<float>(this.CameraClass.SetOverallVisibility));
		base.method_0<int>(this.Gparam_0.MipStreamingBufferSize, new Action<int>(this.CameraClass.SetMipStreamingBufferSize));
		base.method_0<int>(this.Gparam_0.MipStreamingIOCount, new Action<int>(this.CameraClass.SetMipStreamingIOCount));
		base.method_0<ESSAOMode>(this.Gparam_0.Ssao, new Action<ESSAOMode>(this.CameraClass.SetSSAO));
		base.method_0<float>(this.Gparam_0.Sharpen, new Action<float>(this.CameraClass.SetSharpen));
		base.method_0<ESSRMode>(this.Gparam_0.SSR, new Action<ESSRMode>(this.CameraClass.SetSSR));
		base.method_0<bool>(this.Gparam_0.ZBlur, new Action<bool>(this.CameraClass.SetZBlur));
		base.method_0<bool>(this.Gparam_0.ChromaticAberrations, new Action<bool>(this.CameraClass.SetChromaticAberration));
		base.method_0<bool>(this.Gparam_0.Noise, new Action<bool>(this.CameraClass.SetNoise));
		base.method_0<ENvidiaReflexMode>(this.Gparam_0.NVidiaReflex, new Action<ENvidiaReflexMode>(this.CameraClass.ReflexController.SetNvidiaReflexModeInstant));
		base.method_0<ESamplingMode>(this.Gparam_0.SuperSampling, new Action<ESamplingMode>(this.method_4));
		base.method_0<EAntialiasingMode>(this.Gparam_0.AntiAliasing, new Action<EAntialiasingMode>(this.method_5));
		base.method_0<EDLSSMode>(this.Gparam_0.DLSSMode, new Action<EDLSSMode>(this.method_6));
		base.method_0<EFSR2Mode>(this.Gparam_0.FSR2Mode, new Action<EFSR2Mode>(this.method_7));
		base.method_0<EFSR3Mode>(this.Gparam_0.FSR3Mode, new Action<EFSR3Mode>(this.method_8));
		base.method_0<EFSR2Mode>(this.Gparam_0.FSR2Mode, new Action<EFSR2Mode>(this.method_9));
		base.method_0<EFSR3Mode>(this.Gparam_0.FSR3Mode, new Action<EFSR3Mode>(this.method_10));
		base.method_0<EDLSSPreset>(this.Gparam_0.DLSSPreset, new Action<EDLSSPreset>(this.method_11));
	}

	// Token: 0x06009D91 RID: 40337 RVA: 0x001E098D File Offset: 0x001DEB8D
	[CompilerGenerated]
	public void method_3(GStruct293 displaySettings)
	{
		this.CameraClass.SetAspectRatio(displaySettings.AspectRatio.Division);
	}

	// Token: 0x06009D92 RID: 40338 RVA: 0x004DA500 File Offset: 0x004D8700
	[CompilerGenerated]
	public void method_4(ESamplingMode x)
	{
		float superSamplingFromQuality = GraphicsSettingsClass.GetSuperSamplingFromQuality(x);
		this.CameraClass.SetSuperSampling(superSamplingFromQuality);
	}

	// Token: 0x06009D93 RID: 40339 RVA: 0x001E09A6 File Offset: 0x001DEBA6
	[CompilerGenerated]
	public void method_5(EAntialiasingMode x)
	{
		this.CameraClass.SetAntiAliasing(x, this.Gparam_0.DLSSMode, this.Gparam_0.FSR2Mode, this.Gparam_0.FSR3Mode);
	}

	// Token: 0x06009D94 RID: 40340 RVA: 0x001E09E4 File Offset: 0x001DEBE4
	[CompilerGenerated]
	public void method_6(EDLSSMode x)
	{
		this.CameraClass.SetAntiAliasing(this.Gparam_0.AntiAliasing, x, this.Gparam_0.FSR2Mode, this.Gparam_0.FSR3Mode);
	}

	// Token: 0x06009D95 RID: 40341 RVA: 0x001E0A22 File Offset: 0x001DEC22
	[CompilerGenerated]
	public void method_7(EFSR2Mode x)
	{
		this.CameraClass.SetAntiAliasing(this.Gparam_0.AntiAliasing, this.Gparam_0.DLSSMode, x, this.Gparam_0.FSR3Mode);
	}

	// Token: 0x06009D96 RID: 40342 RVA: 0x001E0A60 File Offset: 0x001DEC60
	[CompilerGenerated]
	public void method_8(EFSR3Mode x)
	{
		this.CameraClass.SetAntiAliasing(this.Gparam_0.AntiAliasing, this.Gparam_0.DLSSMode, this.Gparam_0.FSR2Mode, x);
	}

	// Token: 0x06009D97 RID: 40343 RVA: 0x001E0A9E File Offset: 0x001DEC9E
	[CompilerGenerated]
	public void method_9(EFSR2Mode x)
	{
		this.CameraClass.SetFSR2(x);
	}

	// Token: 0x06009D98 RID: 40344 RVA: 0x001E0AAC File Offset: 0x001DECAC
	[CompilerGenerated]
	public void method_10(EFSR3Mode x)
	{
		this.CameraClass.SetFSR3(x);
	}

	// Token: 0x06009D99 RID: 40345 RVA: 0x001E0ABA File Offset: 0x001DECBA
	[CompilerGenerated]
	public void method_11(EDLSSPreset x)
	{
		this.CameraClass.SetDLSSPreset(x);
	}

	// Token: 0x04007FC9 RID: 32713
	[NonSerialized]
	public CameraClass CameraClass;
}
