using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CE7 RID: 7399
	[Serializable]
	public class MaterialColor : MaterialData
	{
		// Token: 0x0600E25E RID: 57950 RVA: 0x0059DF3C File Offset: 0x0059C13C
		public override void TurnLights(bool on)
		{
			if (this.Renderer != null && this.Mpb != null)
			{
				this.Mpb.SetColor(this.ParemeterName, on ? this.ColorOn : this.ColorOff);
				this.Renderer.SetPropertyBlock(this.Mpb);
			}
		}

		// Token: 0x0600E25F RID: 57951 RVA: 0x0059DF94 File Offset: 0x0059C194
		public override void SetIntensity(float intensity)
		{
			if (this.Renderer != null && this.Mpb != null)
			{
				this.Mpb.SetColor(this.ParemeterName, Color.Lerp(this.ColorOff, this.ColorOn, intensity));
				this.Renderer.SetPropertyBlock(this.Mpb);
			}
		}

		// Token: 0x0400AB0D RID: 43789
		public string ParemeterName;

		// Token: 0x0400AB0E RID: 43790
		[ColorUsage(true, true)]
		public Color ColorOn;

		// Token: 0x0400AB0F RID: 43791
		[ColorUsage(true, true)]
		public Color ColorOff;
	}
}
