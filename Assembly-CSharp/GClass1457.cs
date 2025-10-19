using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000D90 RID: 3472
public abstract class GClass1457
{
	// Token: 0x06006AA9 RID: 27305 RVA: 0x001BF1B0 File Offset: 0x001BD3B0
	public static void DrawBoxCastOnHit(Vector3 origin, Vector3 halfExtents, Quaternion orientation, Vector3 direction, float hitInfoDistance, Color color)
	{
		origin = GClass1457.smethod_0(origin, direction, hitInfoDistance);
		GClass1457.DrawBox(origin, halfExtents, orientation, color);
	}

	// Token: 0x06006AAA RID: 27306 RVA: 0x0042E6C8 File Offset: 0x0042C8C8
	public static void DrawBoxCastBox(Vector3 origin, Vector3 halfExtents, Quaternion orientation, Vector3 direction, float distance, Color color)
	{
		direction.Normalize();
		GClass1457.GStruct143 box = new GClass1457.GStruct143(origin, halfExtents, orientation);
		GClass1457.GStruct143 box2 = new GClass1457.GStruct143(origin + direction * distance, halfExtents, orientation);
		Debug.DrawLine(box.backBottomLeft, box2.backBottomLeft, color);
		Debug.DrawLine(box.backBottomRight, box2.backBottomRight, color);
		Debug.DrawLine(box.backTopLeft, box2.backTopLeft, color);
		Debug.DrawLine(box.backTopRight, box2.backTopRight, color);
		Debug.DrawLine(box.frontTopLeft, box2.frontTopLeft, color);
		Debug.DrawLine(box.frontTopRight, box2.frontTopRight, color);
		Debug.DrawLine(box.frontBottomLeft, box2.frontBottomLeft, color);
		Debug.DrawLine(box.frontBottomRight, box2.frontBottomRight, color);
		GClass1457.DrawBox(box, color);
		GClass1457.DrawBox(box2, color);
	}

	// Token: 0x06006AAB RID: 27307 RVA: 0x001BF1C9 File Offset: 0x001BD3C9
	public static void DrawBox(Vector3 origin, Vector3 halfExtents, Quaternion orientation, Color color)
	{
		GClass1457.DrawBox(new GClass1457.GStruct143(origin, halfExtents, orientation), color);
	}

	// Token: 0x06006AAC RID: 27308 RVA: 0x001BF1D9 File Offset: 0x001BD3D9
	public static void DrawBox(Vector3 origin, Vector3 halfExtents, Quaternion orientation, Color color, float duration)
	{
		GClass1457.DrawBox(new GClass1457.GStruct143(origin, halfExtents, orientation), color, duration);
	}

	// Token: 0x06006AAD RID: 27309 RVA: 0x0042E7B8 File Offset: 0x0042C9B8
	public static void DrawBox(GClass1457.GStruct143 box, Color color)
	{
		Debug.DrawLine(box.frontTopLeft, box.frontTopRight, color);
		Debug.DrawLine(box.frontTopRight, box.frontBottomRight, color);
		Debug.DrawLine(box.frontBottomRight, box.frontBottomLeft, color);
		Debug.DrawLine(box.frontBottomLeft, box.frontTopLeft, color);
		Debug.DrawLine(box.backTopLeft, box.backTopRight, color);
		Debug.DrawLine(box.backTopRight, box.backBottomRight, color);
		Debug.DrawLine(box.backBottomRight, box.backBottomLeft, color);
		Debug.DrawLine(box.backBottomLeft, box.backTopLeft, color);
		Debug.DrawLine(box.frontTopLeft, box.backTopLeft, color);
		Debug.DrawLine(box.frontTopRight, box.backTopRight, color);
		Debug.DrawLine(box.frontBottomRight, box.backBottomRight, color);
		Debug.DrawLine(box.frontBottomLeft, box.backBottomLeft, color);
	}

	// Token: 0x06006AAE RID: 27310 RVA: 0x0042E8B8 File Offset: 0x0042CAB8
	public static void DrawBox(GClass1457.GStruct143 box, Color color, float time)
	{
		Debug.DrawLine(box.frontTopLeft, box.frontTopRight, color, time);
		Debug.DrawLine(box.frontTopRight, box.frontBottomRight, color, time);
		Debug.DrawLine(box.frontBottomRight, box.frontBottomLeft, color, time);
		Debug.DrawLine(box.frontBottomLeft, box.frontTopLeft, color, time);
		Debug.DrawLine(box.backTopLeft, box.backTopRight, color, time);
		Debug.DrawLine(box.backTopRight, box.backBottomRight, color, time);
		Debug.DrawLine(box.backBottomRight, box.backBottomLeft, color, time);
		Debug.DrawLine(box.backBottomLeft, box.backTopLeft, color, time);
		Debug.DrawLine(box.frontTopLeft, box.backTopLeft, color, time);
		Debug.DrawLine(box.frontTopRight, box.backTopRight, color, time);
		Debug.DrawLine(box.frontBottomRight, box.backBottomRight, color, time);
		Debug.DrawLine(box.frontBottomLeft, box.backBottomLeft, color, time);
	}

	// Token: 0x06006AAF RID: 27311 RVA: 0x001BF1EB File Offset: 0x001BD3EB
	public static Vector3 smethod_0(Vector3 origin, Vector3 direction, float hitInfoDistance)
	{
		return origin + direction.normalized * hitInfoDistance;
	}

	// Token: 0x06006AB0 RID: 27312 RVA: 0x0042E9C4 File Offset: 0x0042CBC4
	public static Vector3 smethod_1(Vector3 point, Vector3 pivot, Quaternion rotation)
	{
		Vector3 point2 = point - pivot;
		return pivot + rotation * point2;
	}

	// Token: 0x02002796 RID: 10134
	public struct GStruct143
	{
		// Token: 0x17002E76 RID: 11894
		// (get) Token: 0x06011CE0 RID: 72928 RVA: 0x002395DF File Offset: 0x002377DF
		// (set) Token: 0x06011CE1 RID: 72929 RVA: 0x002395E7 File Offset: 0x002377E7
		public Vector3 localFrontTopLeft { readonly get; set; }

		// Token: 0x17002E77 RID: 11895
		// (get) Token: 0x06011CE2 RID: 72930 RVA: 0x002395F0 File Offset: 0x002377F0
		// (set) Token: 0x06011CE3 RID: 72931 RVA: 0x002395F8 File Offset: 0x002377F8
		public Vector3 localFrontTopRight { readonly get; set; }

		// Token: 0x17002E78 RID: 11896
		// (get) Token: 0x06011CE4 RID: 72932 RVA: 0x00239601 File Offset: 0x00237801
		// (set) Token: 0x06011CE5 RID: 72933 RVA: 0x00239609 File Offset: 0x00237809
		public Vector3 localFrontBottomLeft { readonly get; set; }

		// Token: 0x17002E79 RID: 11897
		// (get) Token: 0x06011CE6 RID: 72934 RVA: 0x00239612 File Offset: 0x00237812
		// (set) Token: 0x06011CE7 RID: 72935 RVA: 0x0023961A File Offset: 0x0023781A
		public Vector3 localFrontBottomRight { readonly get; set; }

		// Token: 0x17002E7A RID: 11898
		// (get) Token: 0x06011CE8 RID: 72936 RVA: 0x00239623 File Offset: 0x00237823
		public Vector3 localBackTopLeft
		{
			get
			{
				return -this.localFrontBottomRight;
			}
		}

		// Token: 0x17002E7B RID: 11899
		// (get) Token: 0x06011CE9 RID: 72937 RVA: 0x00239630 File Offset: 0x00237830
		public Vector3 localBackTopRight
		{
			get
			{
				return -this.localFrontBottomLeft;
			}
		}

		// Token: 0x17002E7C RID: 11900
		// (get) Token: 0x06011CEA RID: 72938 RVA: 0x0023963D File Offset: 0x0023783D
		public Vector3 localBackBottomLeft
		{
			get
			{
				return -this.localFrontTopRight;
			}
		}

		// Token: 0x17002E7D RID: 11901
		// (get) Token: 0x06011CEB RID: 72939 RVA: 0x0023964A File Offset: 0x0023784A
		public Vector3 localBackBottomRight
		{
			get
			{
				return -this.localFrontTopLeft;
			}
		}

		// Token: 0x17002E7E RID: 11902
		// (get) Token: 0x06011CEC RID: 72940 RVA: 0x00239657 File Offset: 0x00237857
		public Vector3 frontTopLeft
		{
			get
			{
				return this.localFrontTopLeft + this.origin;
			}
		}

		// Token: 0x17002E7F RID: 11903
		// (get) Token: 0x06011CED RID: 72941 RVA: 0x0023966A File Offset: 0x0023786A
		public Vector3 frontTopRight
		{
			get
			{
				return this.localFrontTopRight + this.origin;
			}
		}

		// Token: 0x17002E80 RID: 11904
		// (get) Token: 0x06011CEE RID: 72942 RVA: 0x0023967D File Offset: 0x0023787D
		public Vector3 frontBottomLeft
		{
			get
			{
				return this.localFrontBottomLeft + this.origin;
			}
		}

		// Token: 0x17002E81 RID: 11905
		// (get) Token: 0x06011CEF RID: 72943 RVA: 0x00239690 File Offset: 0x00237890
		public Vector3 frontBottomRight
		{
			get
			{
				return this.localFrontBottomRight + this.origin;
			}
		}

		// Token: 0x17002E82 RID: 11906
		// (get) Token: 0x06011CF0 RID: 72944 RVA: 0x002396A3 File Offset: 0x002378A3
		public Vector3 backTopLeft
		{
			get
			{
				return this.localBackTopLeft + this.origin;
			}
		}

		// Token: 0x17002E83 RID: 11907
		// (get) Token: 0x06011CF1 RID: 72945 RVA: 0x002396B6 File Offset: 0x002378B6
		public Vector3 backTopRight
		{
			get
			{
				return this.localBackTopRight + this.origin;
			}
		}

		// Token: 0x17002E84 RID: 11908
		// (get) Token: 0x06011CF2 RID: 72946 RVA: 0x002396C9 File Offset: 0x002378C9
		public Vector3 backBottomLeft
		{
			get
			{
				return this.localBackBottomLeft + this.origin;
			}
		}

		// Token: 0x17002E85 RID: 11909
		// (get) Token: 0x06011CF3 RID: 72947 RVA: 0x002396DC File Offset: 0x002378DC
		public Vector3 backBottomRight
		{
			get
			{
				return this.localBackBottomRight + this.origin;
			}
		}

		// Token: 0x17002E86 RID: 11910
		// (get) Token: 0x06011CF4 RID: 72948 RVA: 0x002396EF File Offset: 0x002378EF
		// (set) Token: 0x06011CF5 RID: 72949 RVA: 0x002396F7 File Offset: 0x002378F7
		public Vector3 origin { readonly get; set; }

		// Token: 0x06011CF6 RID: 72950 RVA: 0x00239700 File Offset: 0x00237900
		public GStruct143(Vector3 origin, Vector3 halfExtents, Quaternion orientation)
		{
			this = new GClass1457.GStruct143(origin, halfExtents);
			this.Rotate(orientation);
		}

		// Token: 0x06011CF7 RID: 72951 RVA: 0x00673E38 File Offset: 0x00672038
		public GStruct143(Vector3 origin, Vector3 halfExtents)
		{
			this = default(GClass1457.GStruct143);
			this.localFrontTopLeft = new Vector3(-halfExtents.x, halfExtents.y, -halfExtents.z);
			this.localFrontTopRight = new Vector3(halfExtents.x, halfExtents.y, -halfExtents.z);
			this.localFrontBottomLeft = new Vector3(-halfExtents.x, -halfExtents.y, -halfExtents.z);
			this.localFrontBottomRight = new Vector3(halfExtents.x, -halfExtents.y, -halfExtents.z);
			this.origin = origin;
		}

		// Token: 0x06011CF8 RID: 72952 RVA: 0x00673ED0 File Offset: 0x006720D0
		public void Rotate(Quaternion orientation)
		{
			this.localFrontTopLeft = GClass1457.smethod_1(this.localFrontTopLeft, Vector3.zero, orientation);
			this.localFrontTopRight = GClass1457.smethod_1(this.localFrontTopRight, Vector3.zero, orientation);
			this.localFrontBottomLeft = GClass1457.smethod_1(this.localFrontBottomLeft, Vector3.zero, orientation);
			this.localFrontBottomRight = GClass1457.smethod_1(this.localFrontBottomRight, Vector3.zero, orientation);
		}

		// Token: 0x0400E5B8 RID: 58808
		[CompilerGenerated]
		[NonSerialized]
		public Vector3 Vector3_0;

		// Token: 0x0400E5B9 RID: 58809
		[CompilerGenerated]
		[NonSerialized]
		public Vector3 Vector3_1;

		// Token: 0x0400E5BA RID: 58810
		[CompilerGenerated]
		[NonSerialized]
		public Vector3 Vector3_2;

		// Token: 0x0400E5BB RID: 58811
		[CompilerGenerated]
		[NonSerialized]
		public Vector3 Vector3_3;

		// Token: 0x0400E5BC RID: 58812
		[CompilerGenerated]
		[NonSerialized]
		public Vector3 Vector3_4;
	}
}
