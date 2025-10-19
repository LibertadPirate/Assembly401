using System;
using EFT.Rendering.Clouds;

// Token: 0x02001310 RID: 4880
public abstract class GClass2384
{
	// Token: 0x06009CB6 RID: 40118
	public abstract void Build();

	// Token: 0x06009CB7 RID: 40119
	public abstract void Cleanup();

	// Token: 0x06009CB8 RID: 40120 RVA: 0x001DFF1A File Offset: 0x001DE11A
	public virtual bool GetSunLightCookieParameters(CloudSettings settings, GClass2383 parameters, out GStruct292 cookieParams)
	{
		cookieParams = default(GStruct292);
		return false;
	}

	// Token: 0x06009CB9 RID: 40121 RVA: 0x001DFF24 File Offset: 0x001DE124
	public virtual void RenderSunLightCookie(GStruct291 builtinParams)
	{
	}

	// Token: 0x06009CBA RID: 40122
	public abstract bool vmethod_0(GClass2383 builtinParams);

	// Token: 0x06009CBB RID: 40123 RVA: 0x001DFF26 File Offset: 0x001DE126
	public virtual void PreRenderClouds(GClass2383 builtinParams, bool renderForCubemap)
	{
	}

	// Token: 0x06009CBC RID: 40124 RVA: 0x001DFF28 File Offset: 0x001DE128
	public virtual bool RequiresPreRenderClouds(GClass2383 builtinParams)
	{
		return false;
	}

	// Token: 0x06009CBD RID: 40125
	public abstract void RenderClouds(GClass2383 builtinParams, bool renderForCubemap);

	// Token: 0x06009CBE RID: 40126 RVA: 0x001DFF2B File Offset: 0x001DE12B
	public GClass2384()
	{
	}

	// Token: 0x04007F57 RID: 32599
	public bool SupportDynamicSunLight = true;
}
