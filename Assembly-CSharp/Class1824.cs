using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Settings.Graphics;
using UnityEngine;

// Token: 0x02001323 RID: 4899
public abstract class Class1824
{
	// Token: 0x17001751 RID: 5969
	// (get) Token: 0x06009D4B RID: 40267 RVA: 0x001E075E File Offset: 0x001DE95E
	public static AspectRatio[] AspectRatio_0
	{
		get
		{
			return Class1824.smethod_1(Class1826.smethod_19()).ToArray<AspectRatio>();
		}
	}

	// Token: 0x17001752 RID: 5970
	// (get) Token: 0x06009D4C RID: 40268 RVA: 0x001E076F File Offset: 0x001DE96F
	public static ReadOnlyCollection<AspectRatio> ReadOnlyCollection_0
	{
		get
		{
			return Class1824.AspectRatio_0.OrderByDescending(new Func<AspectRatio, int>(Class1824.Class1825.class1825_0.method_0)).ToList<AspectRatio>().AsReadOnly();
		}
	}

	// Token: 0x06009D4D RID: 40269 RVA: 0x004D8DA0 File Offset: 0x004D6FA0
	public static AspectRatio smethod_0(this EftResolution resolution)
	{
		AspectRatio result = Class1824.smethod_5(resolution.Width, resolution.Height);
		Class1824.smethod_2(ref result);
		return result;
	}

	// Token: 0x06009D4E RID: 40270 RVA: 0x004D8DC8 File Offset: 0x004D6FC8
	public static HashSet<AspectRatio> smethod_1(EftResolution[] resolutions)
	{
		HashSet<AspectRatio> hashSet = new HashSet<AspectRatio>();
		foreach (EftResolution eftResolution in resolutions)
		{
			AspectRatio item = eftResolution.smethod_0();
			hashSet.Add(item);
		}
		return hashSet;
	}

	// Token: 0x06009D4F RID: 40271 RVA: 0x004D8E08 File Offset: 0x004D7008
	public static bool smethod_2(ref AspectRatio aspectRatio)
	{
		bool flag = Screen.width > Screen.height;
		if (Class1824.smethod_3(ref aspectRatio, flag))
		{
			return true;
		}
		foreach (AspectRatio aspectRatio2 in flag ? Class1824.AspectRatio_0_1 : Class1824.AspectRatio_1)
		{
			if (Class1824.smethod_4(aspectRatio2, aspectRatio))
			{
				aspectRatio = aspectRatio2;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06009D50 RID: 40272 RVA: 0x004D8E68 File Offset: 0x004D7068
	public static bool smethod_3(ref AspectRatio aspectRatio, bool isLandscape)
	{
		if (isLandscape)
		{
			if (aspectRatio != new AspectRatio(8, 5) && aspectRatio != new AspectRatio(25, 16))
			{
				return false;
			}
			aspectRatio = new AspectRatio(16, 10);
			return true;
		}
		else
		{
			if (aspectRatio != new AspectRatio(5, 8) && aspectRatio != new AspectRatio(16, 25))
			{
				return false;
			}
			aspectRatio = new AspectRatio(10, 16);
			return true;
		}
	}

	// Token: 0x06009D51 RID: 40273 RVA: 0x004D8EF4 File Offset: 0x004D70F4
	public static bool smethod_4(in AspectRatio first, in AspectRatio second)
	{
		AspectRatio aspectRatio = first;
		float division = aspectRatio.Division;
		aspectRatio = second;
		return Math.Abs(division - aspectRatio.Division) < 0.04f;
	}

	// Token: 0x06009D52 RID: 40274 RVA: 0x004D8F2C File Offset: 0x004D712C
	public static AspectRatio smethod_5(int width, int height)
	{
		int num = Class1824.smethod_6(width, height);
		return new AspectRatio(width / num, height / num);
	}

	// Token: 0x06009D53 RID: 40275 RVA: 0x001E07A4 File Offset: 0x001DE9A4
	public static int smethod_6(int a, int b)
	{
		while (b != 0)
		{
			int num = a;
			a = b;
			b = num % b;
		}
		return a;
	}

	// Token: 0x04007F9B RID: 32667
	[NonSerialized]
	public const float Float_0 = 0.04f;

	// Token: 0x04007F9C RID: 32668
	[NonSerialized]
	public static AspectRatio[] AspectRatio_0_1 = new AspectRatio[]
	{
		new AspectRatio(3, 2),
		new AspectRatio(4, 3),
		new AspectRatio(5, 3),
		new AspectRatio(5, 4),
		new AspectRatio(8, 5),
		new AspectRatio(16, 9),
		new AspectRatio(16, 10),
		new AspectRatio(19, 10),
		new AspectRatio(21, 9),
		new AspectRatio(25, 16),
		new AspectRatio(32, 9)
	};

	// Token: 0x04007F9D RID: 32669
	[NonSerialized]
	public static AspectRatio[] AspectRatio_1 = new AspectRatio[]
	{
		new AspectRatio(2, 3),
		new AspectRatio(3, 4),
		new AspectRatio(3, 5),
		new AspectRatio(4, 5),
		new AspectRatio(5, 8),
		new AspectRatio(9, 16),
		new AspectRatio(10, 16),
		new AspectRatio(10, 19),
		new AspectRatio(9, 21),
		new AspectRatio(16, 25),
		new AspectRatio(9, 32)
	};

	// Token: 0x02002CC5 RID: 11461
	[CompilerGenerated]
	[Serializable]
	public class Class1825
	{
		// Token: 0x060131D2 RID: 78290 RVA: 0x00247AAF File Offset: 0x00245CAF
		public int method_0(AspectRatio ratio)
		{
			return ratio.X;
		}

		// Token: 0x0400FB9E RID: 64414
		public static readonly Class1824.Class1825 class1825_0 = new Class1824.Class1825();

		// Token: 0x0400FB9F RID: 64415
		public static Func<AspectRatio, int> func_0;
	}
}
