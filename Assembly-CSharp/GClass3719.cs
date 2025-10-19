using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using JetBrains.Annotations;

// Token: 0x02001D0E RID: 7438
public class GClass3719 : GClass3717
{
	// Token: 0x1700275C RID: 10076
	// (get) Token: 0x0600E3E1 RID: 58337 RVA: 0x005A2898 File Offset: 0x005A0A98
	public override ENodeStatus CurrentStatus
	{
		get
		{
			if (this.Children.All(new Func<GClass3717, bool>(GClass3719.Class2711.class2711_0.method_0)))
			{
				return ENodeStatus.FullySelected;
			}
			if (!this.Children.All(new Func<GClass3717, bool>(GClass3719.Class2711.class2711_0.method_1)))
			{
				return ENodeStatus.PartiallySelected;
			}
			return ENodeStatus.Unselected;
		}
	}

	// Token: 0x0600E3E2 RID: 58338 RVA: 0x005A2904 File Offset: 0x005A0B04
	public override void SetSelected(bool value)
	{
		GClass3717[] children = this.Children;
		for (int i = 0; i < children.Length; i++)
		{
			children[i].SetSelected(value);
		}
	}

	// Token: 0x0600E3E3 RID: 58339 RVA: 0x005A2930 File Offset: 0x005A0B30
	public override void SetFilter([CanBeNull] IEnumerable<string> filters)
	{
		if (filters == null)
		{
			return;
		}
		string[] array = (filters as string[]) ?? filters.ToArray<string>();
		if (array.Contains(this.Node.Template.StringId))
		{
			this.SetSelected(true);
			return;
		}
		GClass3717[] children = this.Children;
		for (int i = 0; i < children.Length; i++)
		{
			children[i].SetFilter(array);
		}
	}

	// Token: 0x0600E3E4 RID: 58340 RVA: 0x0020F809 File Offset: 0x0020DA09
	public override IEnumerable<GClass3717> GetSelected()
	{
		if (this.CurrentStatus != ENodeStatus.FullySelected)
		{
			return this.Children.SelectMany(new Func<GClass3717, IEnumerable<GClass3717>>(GClass3719.Class2711.class2711_0.method_2));
		}
		return Enumerable.Repeat<GClass3717>(this, 1);
	}

	// Token: 0x0600E3E5 RID: 58341 RVA: 0x005A2990 File Offset: 0x005A0B90
	public override void GetSelectedLeavesNonAlloc(List<GClass3717> list)
	{
		GClass3717[] children = this.Children;
		for (int i = 0; i < children.Length; i++)
		{
			children[i].GetSelectedLeavesNonAlloc(list);
		}
	}

	// Token: 0x0400AC1B RID: 44059
	public bool Open;

	// Token: 0x0400AC1C RID: 44060
	public GClass3717[] Children;

	// Token: 0x02003380 RID: 13184
	[CompilerGenerated]
	[Serializable]
	public class Class2711
	{
		// Token: 0x06014887 RID: 84103 RVA: 0x00256F21 File Offset: 0x00255121
		public bool method_0(GClass3717 x)
		{
			return x.CurrentStatus == ENodeStatus.FullySelected;
		}

		// Token: 0x06014888 RID: 84104 RVA: 0x00256F2C File Offset: 0x0025512C
		public bool method_1(GClass3717 x)
		{
			return x.CurrentStatus == ENodeStatus.Unselected;
		}

		// Token: 0x06014889 RID: 84105 RVA: 0x00256F37 File Offset: 0x00255137
		public IEnumerable<GClass3717> method_2(GClass3717 x)
		{
			return x.GetSelected();
		}

		// Token: 0x0401130B RID: 70411
		public static readonly GClass3719.Class2711 class2711_0 = new GClass3719.Class2711();

		// Token: 0x0401130C RID: 70412
		public static Func<GClass3717, bool> func_0;

		// Token: 0x0401130D RID: 70413
		public static Func<GClass3717, bool> func_1;

		// Token: 0x0401130E RID: 70414
		public static Func<GClass3717, IEnumerable<GClass3717>> func_2;
	}
}
