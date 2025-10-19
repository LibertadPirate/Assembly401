using System;

// Token: 0x02001A7F RID: 6783
public struct GStruct423
{
	// Token: 0x0600CF59 RID: 53081 RVA: 0x00200731 File Offset: 0x001FE931
	public GStruct423(int x, int y, int width, int height)
	{
		this.X = x;
		this.Y = y;
		this.Width = width;
		this.Height = height;
	}

	// Token: 0x0600CF5A RID: 53082 RVA: 0x00200750 File Offset: 0x001FE950
	public bool Equals(GStruct423 other)
	{
		return this.X == other.X && this.Y == other.Y && this.Width == other.Width && this.Height == other.Height;
	}

	// Token: 0x0600CF5B RID: 53083 RVA: 0x00563940 File Offset: 0x00561B40
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is GStruct423)
		{
			GStruct423 other = (GStruct423)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x0600CF5C RID: 53084 RVA: 0x0020078C File Offset: 0x001FE98C
	public override int GetHashCode()
	{
		return ((this.X * 397 ^ this.Y) * 397 ^ this.Width) * 397 ^ this.Height;
	}

	// Token: 0x0600CF5D RID: 53085 RVA: 0x0056396C File Offset: 0x00561B6C
	public override string ToString()
	{
		return string.Format("X: {0}, Y: {1}, Width: {2}, Height: {3}", new object[]
		{
			this.X,
			this.Y,
			this.Width,
			this.Height
		});
	}

	// Token: 0x0400A15E RID: 41310
	public int X;

	// Token: 0x0400A15F RID: 41311
	public int Y;

	// Token: 0x0400A160 RID: 41312
	public int Width;

	// Token: 0x0400A161 RID: 41313
	public int Height;
}
