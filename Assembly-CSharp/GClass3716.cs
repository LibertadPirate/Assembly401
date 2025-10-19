using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Interactive;

// Token: 0x02001D08 RID: 7432
public abstract class GClass3716
{
	// Token: 0x0600E3C4 RID: 58308 RVA: 0x005A229C File Offset: 0x005A049C
	public static void Expand(this IEnumerable<GClass3717> source, bool recursive)
	{
		foreach (GClass3717 gclass in source)
		{
			GClass3719 gclass2 = gclass as GClass3719;
			if (gclass2 != null)
			{
				gclass2.Open = (gclass2.CurrentStatus != ENodeStatus.Unselected);
				if (recursive)
				{
					gclass2.Children.Expand(true);
				}
			}
		}
	}

	// Token: 0x0600E3C5 RID: 58309 RVA: 0x005A2308 File Offset: 0x005A0508
	public static void Collapse(this IEnumerable<GClass3717> source, bool recursive)
	{
		foreach (GClass3717 gclass in source)
		{
			GClass3719 gclass2 = gclass as GClass3719;
			if (gclass2 != null)
			{
				gclass2.Open = false;
				if (recursive)
				{
					gclass2.Children.Collapse(true);
				}
			}
		}
	}

	// Token: 0x0600E3C6 RID: 58310 RVA: 0x0020F728 File Offset: 0x0020D928
	public static IEnumerable<string> GetNodeIds(this IEnumerable<GClass3717> source)
	{
		return source.Select(new Func<GClass3717, string>(GClass3716.Class2709.class2709_0.method_0));
	}

	// Token: 0x0600E3C7 RID: 58311 RVA: 0x005A2368 File Offset: 0x005A0568
	public static IEnumerable<GClass3714> GetItemNodes(this IEnumerable<GClass3717> source)
	{
		return source.Select(new Func<GClass3717, GClass3714>(GClass3716.Class2709.class2709_0.method_1)).Flatten(new Func<GClass3714, IEnumerable<GClass3714>>(GClass3716.Class2709.class2709_0.method_2)).Where(new Func<GClass3714, bool>(GClass3716.Class2709.class2709_0.method_3));
	}

	// Token: 0x0200337D RID: 13181
	[CompilerGenerated]
	[Serializable]
	public class Class2709
	{
		// Token: 0x0601487D RID: 84093 RVA: 0x00256EA5 File Offset: 0x002550A5
		public string method_0(GClass3717 x)
		{
			return x.Node.Id;
		}

		// Token: 0x0601487E RID: 84094 RVA: 0x00256EB2 File Offset: 0x002550B2
		public GClass3714 method_1(GClass3717 x)
		{
			return x.Node;
		}

		// Token: 0x0601487F RID: 84095 RVA: 0x00256EBA File Offset: 0x002550BA
		public IEnumerable<GClass3714> method_2(GClass3714 x)
		{
			return x.Children;
		}

		// Token: 0x06014880 RID: 84096 RVA: 0x00256EC2 File Offset: 0x002550C2
		public bool method_3(GClass3714 x)
		{
			return x.Template.Prefab != null && !string.IsNullOrEmpty(x.Template.Prefab.path);
		}

		// Token: 0x04011302 RID: 70402
		public static readonly GClass3716.Class2709 class2709_0 = new GClass3716.Class2709();

		// Token: 0x04011303 RID: 70403
		public static Func<GClass3717, string> func_0;

		// Token: 0x04011304 RID: 70404
		public static Func<GClass3717, GClass3714> func_1;

		// Token: 0x04011305 RID: 70405
		public static Func<GClass3714, IEnumerable<GClass3714>> func_2;

		// Token: 0x04011306 RID: 70406
		public static Func<GClass3714, bool> func_3;
	}
}
