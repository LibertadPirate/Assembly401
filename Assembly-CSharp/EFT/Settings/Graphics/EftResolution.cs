using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.Settings.Graphics
{
	// Token: 0x02001326 RID: 4902
	[Serializable]
	public struct EftResolution : IEquatable<EftResolution>
	{
		// Token: 0x06009D76 RID: 40310 RVA: 0x001E089C File Offset: 0x001DEA9C
		public EftResolution(Resolution resolution)
		{
			this = new EftResolution(resolution.width, resolution.height);
		}

		// Token: 0x06009D77 RID: 40311 RVA: 0x001E08B2 File Offset: 0x001DEAB2
		public EftResolution(int width, int height)
		{
			this.Width = width;
			this.Height = height;
		}

		// Token: 0x06009D78 RID: 40312 RVA: 0x001E08C2 File Offset: 0x001DEAC2
		public bool Equals(EftResolution other)
		{
			return this.Width == other.Width && this.Height == other.Height;
		}

		// Token: 0x06009D79 RID: 40313 RVA: 0x004D9828 File Offset: 0x004D7A28
		public override bool Equals(object obj)
		{
			if (obj is EftResolution)
			{
				EftResolution other = (EftResolution)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06009D7A RID: 40314 RVA: 0x001E08E2 File Offset: 0x001DEAE2
		public static bool operator ==(EftResolution left, EftResolution right)
		{
			return left.Equals(right);
		}

		// Token: 0x06009D7B RID: 40315 RVA: 0x001E08EC File Offset: 0x001DEAEC
		public static bool operator !=(EftResolution left, EftResolution right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06009D7C RID: 40316 RVA: 0x001E08F9 File Offset: 0x001DEAF9
		public override int GetHashCode()
		{
			return this.Width * 397 ^ this.Height;
		}

		// Token: 0x06009D7D RID: 40317 RVA: 0x004D9850 File Offset: 0x004D7A50
		public override string ToString()
		{
			AspectRatio aspectRatio = this.smethod_0();
			return string.Format("{0}x{1} ({2}:{3})", new object[]
			{
				this.Width,
				this.Height,
				aspectRatio.X,
				aspectRatio.Y
			});
		}

		// Token: 0x04007FA5 RID: 32677
		public int Width;

		// Token: 0x04007FA6 RID: 32678
		public int Height;

		// Token: 0x02002CCC RID: 11468
		public class Class1830 : IComparer<EftResolution>
		{
			// Token: 0x060131E3 RID: 78307 RVA: 0x006B3C18 File Offset: 0x006B1E18
			public virtual int Compare(EftResolution r0, EftResolution r1)
			{
				int num = r0.Width.CompareTo(r1.Width);
				if (num == 0)
				{
					num = r0.Height.CompareTo(r1.Height);
				}
				return num;
			}
		}

		// Token: 0x02002CCD RID: 11469
		public class Class1831 : EftResolution.Class1830
		{
			// Token: 0x060131E5 RID: 78309 RVA: 0x006B3C50 File Offset: 0x006B1E50
			public override int Compare(EftResolution r0, EftResolution r1)
			{
				if (r0.Width > r0.Height)
				{
					return base.Compare(r0, r1);
				}
				int num = r0.Height.CompareTo(r1.Height);
				if (num == 0)
				{
					num = r0.Width.CompareTo(r1.Width);
				}
				return num;
			}
		}
	}
}
