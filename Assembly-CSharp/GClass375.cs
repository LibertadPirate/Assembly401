using System;
using UnityEngine;

// Token: 0x020000FB RID: 251
public class GClass375
{
	// Token: 0x060006CA RID: 1738 RVA: 0x00179F46 File Offset: 0x00178146
	public GClass375(GClass374 s1, GClass374 s2)
	{
		this.S1 = s1;
		this.S2 = s2;
		this.Ang = this.method_0(s1, s2);
		s1.SetLeft(s2, this.Ang);
		s2.SetRight(s1, this.Ang);
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x002812B4 File Offset: 0x0027F4B4
	public float method_0(GClass374 s1, GClass374 s2)
	{
		Vector3 from;
		Vector3 to;
		if (s1.P1 == s2.P2)
		{
			this.Center = s1.P1;
			from = s1.P2.Pos - this.Center.Pos;
			to = s2.P1.Pos - this.Center.Pos;
		}
		else if (s1.P2 == s2.P2)
		{
			this.Center = s1.P2;
			from = s1.P1.Pos - this.Center.Pos;
			to = s2.P1.Pos - this.Center.Pos;
		}
		else if (s1.P1 == s2.P1)
		{
			this.Center = s1.P1;
			from = s1.P2.Pos - this.Center.Pos;
			to = s2.P2.Pos - this.Center.Pos;
		}
		else
		{
			this.Center = s1.P2;
			from = s1.P1.Pos - this.Center.Pos;
			to = s2.P2.Pos - this.Center.Pos;
		}
		return Vector3.Angle(from, to);
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x00281410 File Offset: 0x0027F610
	public void DebugDraw(float up)
	{
		Vector3 offset = up * Vector3.up;
		this.S1.DebugDraw(offset);
		this.S2.DebugDraw(offset);
		GClass810.DebugWireSphere(this.Center.Pos, Color.white, (180f - this.Ang) / 180f, 10f, true);
	}

	// Token: 0x04000612 RID: 1554
	public GClass374 S1;

	// Token: 0x04000613 RID: 1555
	public GClass374 S2;

	// Token: 0x04000614 RID: 1556
	public NavPoint Center;

	// Token: 0x04000615 RID: 1557
	public float Ang;
}
