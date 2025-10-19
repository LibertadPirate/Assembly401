using System;
using UnityEngine;

namespace AmplifyImpostors
{
	// Token: 0x020021D7 RID: 8663
	[Serializable]
	public class TextureOutput
	{
		// Token: 0x06010C89 RID: 68745 RVA: 0x0022E77D File Offset: 0x0022C97D
		public TextureOutput()
		{
		}

		// Token: 0x06010C8A RID: 68746 RVA: 0x0063FD70 File Offset: 0x0063DF70
		public TextureOutput(bool a, string n, TextureScale s, bool sr, TextureChannels c, TextureCompression nc, ImageFormat i)
		{
			this.Active = a;
			this.Name = n;
			this.Scale = s;
			this.SRGB = sr;
			this.Channels = c;
			this.Compression = nc;
			this.ImageFormat = i;
		}

		// Token: 0x06010C8B RID: 68747 RVA: 0x0022E7B3 File Offset: 0x0022C9B3
		public TextureOutput Clone()
		{
			return (TextureOutput)base.MemberwiseClone();
		}

		// Token: 0x0400CE73 RID: 52851
		[SerializeField]
		public int Index = -1;

		// Token: 0x0400CE74 RID: 52852
		[SerializeField]
		public OverrideMask OverrideMask;

		// Token: 0x0400CE75 RID: 52853
		public bool Active = true;

		// Token: 0x0400CE76 RID: 52854
		public string Name = string.Empty;

		// Token: 0x0400CE77 RID: 52855
		public TextureScale Scale = TextureScale.Full;

		// Token: 0x0400CE78 RID: 52856
		public bool SRGB;

		// Token: 0x0400CE79 RID: 52857
		public TextureChannels Channels;

		// Token: 0x0400CE7A RID: 52858
		public TextureCompression Compression = TextureCompression.Normal;

		// Token: 0x0400CE7B RID: 52859
		public ImageFormat ImageFormat = ImageFormat.TGA;
	}
}
