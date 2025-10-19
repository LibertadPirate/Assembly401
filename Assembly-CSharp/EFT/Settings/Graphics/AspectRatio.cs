using System;
using Newtonsoft.Json;

namespace EFT.Settings.Graphics
{
	// Token: 0x02001321 RID: 4897
	[Serializable]
	public struct AspectRatio : IEquatable<AspectRatio>
	{
		// Token: 0x1700174D RID: 5965
		// (get) Token: 0x06009D3C RID: 40252 RVA: 0x001E06AA File Offset: 0x001DE8AA
		// (set) Token: 0x06009D3D RID: 40253 RVA: 0x001E06B2 File Offset: 0x001DE8B2
		public int X { readonly get; set; }

		// Token: 0x1700174E RID: 5966
		// (get) Token: 0x06009D3E RID: 40254 RVA: 0x001E06BB File Offset: 0x001DE8BB
		// (set) Token: 0x06009D3F RID: 40255 RVA: 0x001E06C3 File Offset: 0x001DE8C3
		public int Y { readonly get; set; }

		// Token: 0x1700174F RID: 5967
		// (get) Token: 0x06009D40 RID: 40256 RVA: 0x001E06CC File Offset: 0x001DE8CC
		[JsonIgnore]
		public float Division
		{
			get
			{
				return (float)this.X / (float)this.Y;
			}
		}

		// Token: 0x06009D41 RID: 40257 RVA: 0x001E06DD File Offset: 0x001DE8DD
		public AspectRatio(int x, int y)
		{
			this.X = x;
			this.Y = y;
		}

		// Token: 0x06009D42 RID: 40258 RVA: 0x004D8D0C File Offset: 0x004D6F0C
		public bool Equals(AspectRatio other)
		{
			return this.X.Equals(other.X) && this.Y.Equals(other.Y);
		}

		// Token: 0x06009D43 RID: 40259 RVA: 0x004D8D48 File Offset: 0x004D6F48
		public override bool Equals(object obj)
		{
			if (obj is AspectRatio)
			{
				AspectRatio other = (AspectRatio)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06009D44 RID: 40260 RVA: 0x001E06ED File Offset: 0x001DE8ED
		public static bool operator ==(AspectRatio value1, AspectRatio value2)
		{
			return value1.Equals(value2);
		}

		// Token: 0x06009D45 RID: 40261 RVA: 0x001E06F7 File Offset: 0x001DE8F7
		public static bool operator !=(AspectRatio value1, AspectRatio value2)
		{
			return !value1.Equals(value2);
		}

		// Token: 0x06009D46 RID: 40262 RVA: 0x001E0704 File Offset: 0x001DE904
		public override string ToString()
		{
			return string.Format("{0}:{1}", this.X, this.Y);
		}

		// Token: 0x06009D47 RID: 40263 RVA: 0x004D8D70 File Offset: 0x004D6F70
		public override int GetHashCode()
		{
			return this.X.GetHashCode() * 397 ^ this.Y.GetHashCode();
		}
	}
}
