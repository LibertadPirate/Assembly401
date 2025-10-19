using System;
using EFT.Settings.Graphics;
using UnityEngine;

// Token: 0x02001339 RID: 4921
public class GClass2396
{
	// Token: 0x06009DF1 RID: 40433 RVA: 0x004DB860 File Offset: 0x004D9A60
	public static GClass2396 Create(in GStruct293 settings)
	{
		return new GClass2396
		{
			Index = settings.Display,
			FullScreenResolution = settings.Resolution,
			FullScreenAspectRatio = settings.AspectRatio,
			WindowResolution = settings.Resolution,
			WindowAspectRatio = settings.AspectRatio
		};
	}

	// Token: 0x06009DF2 RID: 40434 RVA: 0x004DB8B0 File Offset: 0x004D9AB0
	public void Update(in GStruct293 settings)
	{
		FullScreenMode fullScreenMode = settings.FullScreenMode;
		if (fullScreenMode != FullScreenMode.ExclusiveFullScreen)
		{
			if (fullScreenMode != FullScreenMode.FullScreenWindow)
			{
				this.WindowResolution = settings.Resolution;
				this.WindowAspectRatio = settings.AspectRatio;
				return;
			}
		}
		this.FullScreenResolution = settings.Resolution;
		this.FullScreenAspectRatio = settings.AspectRatio;
	}

	// Token: 0x06009DF3 RID: 40435 RVA: 0x004DB900 File Offset: 0x004D9B00
	public void ApplyTo(ref GStruct293 settings)
	{
		FullScreenMode fullScreenMode = settings.FullScreenMode;
		if (fullScreenMode != FullScreenMode.ExclusiveFullScreen)
		{
			if (fullScreenMode != FullScreenMode.FullScreenWindow)
			{
				settings.Resolution = this.WindowResolution;
				settings.AspectRatio = this.WindowAspectRatio;
				return;
			}
		}
		settings.Resolution = this.FullScreenResolution;
		settings.AspectRatio = this.FullScreenAspectRatio;
	}

	// Token: 0x04008054 RID: 32852
	public byte Index;

	// Token: 0x04008055 RID: 32853
	public EftResolution FullScreenResolution;

	// Token: 0x04008056 RID: 32854
	public AspectRatio FullScreenAspectRatio;

	// Token: 0x04008057 RID: 32855
	public EftResolution WindowResolution;

	// Token: 0x04008058 RID: 32856
	public AspectRatio WindowAspectRatio;
}
