using System;
using System.Runtime.InteropServices;
using EFT;
using UnityEngine;

// Token: 0x020007CB RID: 1995
[Serializable]
[StructLayout(LayoutKind.Auto)]
public struct SeasonGrass
{
	// Token: 0x17000A45 RID: 2629
	// (get) Token: 0x06004210 RID: 16912 RVA: 0x001A3805 File Offset: 0x001A1A05
	public ResourceKey TextureKey
	{
		get
		{
			return this._textureKey;
		}
	}

	// Token: 0x17000A46 RID: 2630
	// (get) Token: 0x06004211 RID: 16913 RVA: 0x001A380D File Offset: 0x001A1A0D
	public ResourceKey BumpKey
	{
		get
		{
			return this._bumpKey;
		}
	}

	// Token: 0x040035D2 RID: 13778
	[SerializeField]
	[HideInInspector]
	public ResourceKey _textureKey;

	// Token: 0x040035D3 RID: 13779
	[SerializeField]
	[HideInInspector]
	public ResourceKey _bumpKey;

	// Token: 0x040035D4 RID: 13780
	public Color DetailHealthyColor;

	// Token: 0x040035D5 RID: 13781
	public Color DetailDryColor;

	// Token: 0x040035D6 RID: 13782
	public Color WindWaveTintColor;
}
