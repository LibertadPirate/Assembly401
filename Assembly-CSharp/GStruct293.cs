using System;
using EFT.Settings.Graphics;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001325 RID: 4901
public struct GStruct293 : IEquatable<GStruct293>
{
	// Token: 0x06009D73 RID: 40307 RVA: 0x004D9750 File Offset: 0x004D7950
	public bool Equals(GStruct293 other)
	{
		return this.Display == other.Display && this.Resolution.Equals(other.Resolution) && this.AspectRatio.Equals(other.AspectRatio) && this.FullScreenMode == other.FullScreenMode;
	}

	// Token: 0x06009D74 RID: 40308 RVA: 0x004D97A4 File Offset: 0x004D79A4
	public override bool Equals(object obj)
	{
		if (obj is GStruct293)
		{
			GStruct293 other = (GStruct293)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x06009D75 RID: 40309 RVA: 0x004D97CC File Offset: 0x004D79CC
	public override int GetHashCode()
	{
		return (((int)this.Display * 397 ^ this.Resolution.GetHashCode()) * 397 ^ this.AspectRatio.GetHashCode()) * 397 ^ this.FullScreenMode.GetHashCode();
	}

	// Token: 0x04007FA1 RID: 32673
	public byte Display;

	// Token: 0x04007FA2 RID: 32674
	[JsonConverter(typeof(GClass2393))]
	public FullScreenMode FullScreenMode;

	// Token: 0x04007FA3 RID: 32675
	public EftResolution Resolution;

	// Token: 0x04007FA4 RID: 32676
	public AspectRatio AspectRatio;
}
