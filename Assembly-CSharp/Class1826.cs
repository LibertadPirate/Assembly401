using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Settings.Graphics;
using UnityEngine;

// Token: 0x02001324 RID: 4900
public abstract class Class1826
{
	// Token: 0x06009D55 RID: 40277 RVA: 0x004D90C4 File Offset: 0x004D72C4
	public static Vector2Int smethod_0()
	{
		Vector2Int result;
		try
		{
			result = Class1826.Class1827.smethod_0();
		}
		catch (Exception)
		{
			result = Vector2Int.zero;
		}
		return result;
	}

	// Token: 0x17001753 RID: 5971
	// (get) Token: 0x06009D56 RID: 40278 RVA: 0x001E07B9 File Offset: 0x001DE9B9
	public static TimeSpan TimeSpan_0
	{
		get
		{
			return TimeSpan.FromMilliseconds(300.0);
		}
	}

	// Token: 0x06009D57 RID: 40279 RVA: 0x004D90F4 File Offset: 0x004D72F4
	public static bool smethod_1()
	{
		IReadOnlyList<DisplayInfo> layout = Class1826.smethod_2();
		bool result;
		try
		{
			result = Class1826.smethod_3(layout);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			result = false;
		}
		return result;
	}

	// Token: 0x06009D58 RID: 40280 RVA: 0x001E07C9 File Offset: 0x001DE9C9
	public static IReadOnlyList<DisplayInfo> smethod_2()
	{
		Class1826.List_0.Clear();
		Screen.GetDisplayLayout(Class1826.List_0);
		return Class1826.List_0;
	}

	// Token: 0x06009D59 RID: 40281 RVA: 0x004D912C File Offset: 0x004D732C
	public static bool smethod_3(IReadOnlyList<DisplayInfo> layout)
	{
		for (int i = 0; i < layout.Count; i++)
		{
			DisplayInfo displayInfo = layout[i];
			if (string.IsNullOrEmpty(displayInfo.name) && (displayInfo.height == 0 || displayInfo.width == 0))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06009D5A RID: 40282 RVA: 0x001E07E4 File Offset: 0x001DE9E4
	public static int smethod_4()
	{
		return Class1826.smethod_2().Count;
	}

	// Token: 0x06009D5B RID: 40283 RVA: 0x004D9174 File Offset: 0x004D7374
	public static Task smethod_5(string message, bool logErrors = false)
	{
		Class1826.Struct585 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.message = message;
		@struct.logErrors = logErrors;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class1826.Struct585>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009D5C RID: 40284 RVA: 0x004D91C0 File Offset: 0x004D73C0
	public static bool smethod_6()
	{
		bool result;
		try
		{
			DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
			mainWindowDisplayInfo.smethod_9();
			result = true;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06009D5D RID: 40285 RVA: 0x004D91F8 File Offset: 0x004D73F8
	public static byte smethod_7()
	{
		DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
		return mainWindowDisplayInfo.smethod_8();
	}

	// Token: 0x06009D5E RID: 40286 RVA: 0x004D9214 File Offset: 0x004D7414
	public static byte smethod_8(this DisplayInfo displayInfo)
	{
		try
		{
			return displayInfo.smethod_9();
		}
		catch
		{
		}
		return 0;
	}

	// Token: 0x06009D5F RID: 40287 RVA: 0x004D9240 File Offset: 0x004D7440
	public static byte smethod_9(this DisplayInfo displayInfo)
	{
		IReadOnlyList<DisplayInfo> readOnlyList = Class1826.smethod_2();
		byte b = 0;
		while ((int)b < readOnlyList.Count)
		{
			if (readOnlyList[(int)b].Equals(displayInfo))
			{
				return b;
			}
			b += 1;
		}
		throw new InvalidDataException("displayInfo name:" + displayInfo.name + " " + string.Format("({0},{1})", displayInfo.width, displayInfo.height));
	}

	// Token: 0x06009D60 RID: 40288 RVA: 0x001E07F0 File Offset: 0x001DE9F0
	public static Display smethod_10()
	{
		return Class1826.smethod_11(Class1826.smethod_7());
	}

	// Token: 0x06009D61 RID: 40289 RVA: 0x004D92B8 File Offset: 0x004D74B8
	public static Display smethod_11(byte displayIndex)
	{
		IReadOnlyList<DisplayInfo> readOnlyList = Class1826.smethod_2();
		Display[] displays = Display.displays;
		if (displays.Length == readOnlyList.Count)
		{
			return displays[(int)displayIndex];
		}
		if ((int)displayIndex < displays.Length)
		{
			return displays[(int)displayIndex];
		}
		return Class1826.smethod_15(displays);
	}

	// Token: 0x06009D62 RID: 40290 RVA: 0x001E07FC File Offset: 0x001DE9FC
	public static Task smethod_12(int width, int height)
	{
		return Class1826.smethod_13(width, height, Screen.fullScreenMode);
	}

	// Token: 0x06009D63 RID: 40291 RVA: 0x004D92F0 File Offset: 0x004D74F0
	public static Task smethod_13(int width, int height, FullScreenMode mode)
	{
		Class1826.Struct586 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.width = width;
		@struct.height = height;
		@struct.mode = mode;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class1826.Struct586>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009D64 RID: 40292 RVA: 0x004D9344 File Offset: 0x004D7544
	public static Task smethod_14()
	{
		Class1826.Struct587 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class1826.Struct587>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009D65 RID: 40293 RVA: 0x004D9380 File Offset: 0x004D7580
	public static Display smethod_15(Display[] displays)
	{
		foreach (Display display in displays)
		{
			try
			{
				bool systemWidth = display.systemWidth != 0;
				int systemHeight = display.systemHeight;
				if (systemWidth && systemHeight != 0)
				{
					return display;
				}
			}
			catch
			{
			}
		}
		return Display.main;
	}

	// Token: 0x06009D66 RID: 40294 RVA: 0x004D93D4 File Offset: 0x004D75D4
	public static bool smethod_16(byte displayIndex, out DisplayInfo displayInfo)
	{
		IReadOnlyList<DisplayInfo> readOnlyList = Class1826.smethod_2();
		if ((int)displayIndex < readOnlyList.Count)
		{
			displayInfo = readOnlyList[(int)displayIndex];
			return true;
		}
		displayInfo = default(DisplayInfo);
		return false;
	}

	// Token: 0x06009D67 RID: 40295 RVA: 0x004D9408 File Offset: 0x004D7608
	public static GStruct293 smethod_17()
	{
		EftResolution resolution = new EftResolution(Screen.width, Screen.height);
		AspectRatio aspectRatio = resolution.smethod_0();
		return new GStruct293
		{
			Display = Class1826.smethod_7(),
			FullScreenMode = Screen.fullScreenMode,
			Resolution = resolution,
			AspectRatio = aspectRatio
		};
	}

	// Token: 0x06009D68 RID: 40296 RVA: 0x004D9460 File Offset: 0x004D7660
	public static EftResolution smethod_18()
	{
		Class1826.Class1829 @class = new Class1826.Class1829();
		Display display = Class1826.smethod_10();
		@class.systemWidth = display.systemWidth;
		@class.systemHeight = display.systemHeight;
		try
		{
			EftResolution[] source = Class1826.smethod_21().OrderByDescending(new Func<EftResolution, EftResolution>(Class1826.Class1828.class1828_0.method_0), new EftResolution.Class1831()).ToArray<EftResolution>();
			return (Screen.fullScreenMode == FullScreenMode.Windowed) ? source.First<EftResolution>() : source.First(new Func<EftResolution, bool>(@class.method_0));
		}
		catch
		{
		}
		return new EftResolution
		{
			Width = Screen.width,
			Height = Screen.height
		};
	}

	// Token: 0x06009D69 RID: 40297 RVA: 0x001E080A File Offset: 0x001DEA0A
	public static EftResolution[] smethod_19()
	{
		return Class1826.smethod_21().ToArray<EftResolution>();
	}

	// Token: 0x06009D6A RID: 40298 RVA: 0x001E0816 File Offset: 0x001DEA16
	public static ReadOnlyCollection<EftResolution> smethod_20()
	{
		return Class1826.smethod_21().OrderByDescending(new Func<EftResolution, EftResolution>(Class1826.Class1828.class1828_0.method_1), new EftResolution.Class1830()).ToList<EftResolution>().AsReadOnly();
	}

	// Token: 0x06009D6B RID: 40299 RVA: 0x004D9524 File Offset: 0x004D7724
	public static HashSet<EftResolution> smethod_21()
	{
		HashSet<EftResolution> hashSet = new HashSet<EftResolution>();
		bool landscape = Screen.width > Screen.height;
		switch (Screen.fullScreenMode)
		{
		case FullScreenMode.ExclusiveFullScreen:
			hashSet.smethod_24(landscape);
			break;
		case FullScreenMode.FullScreenWindow:
			hashSet.smethod_25(landscape);
			break;
		case FullScreenMode.MaximizedWindow:
			throw new NotSupportedException();
		case FullScreenMode.Windowed:
			hashSet.smethod_26(landscape);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return hashSet;
	}

	// Token: 0x06009D6C RID: 40300 RVA: 0x001E0850 File Offset: 0x001DEA50
	public static bool smethod_22(this Resolution resolution, bool landscape)
	{
		return Class1826.smethod_23(resolution.width, resolution.height, landscape);
	}

	// Token: 0x06009D6D RID: 40301 RVA: 0x001E0866 File Offset: 0x001DEA66
	public static bool smethod_23(int width, int height, bool landscape)
	{
		if (!landscape)
		{
			return width > 600 && height > 800;
		}
		return width > 800 && height > 600;
	}

	// Token: 0x06009D6E RID: 40302 RVA: 0x004D9588 File Offset: 0x004D7788
	public static void smethod_24(this HashSet<EftResolution> resolutions, bool landscape)
	{
		foreach (Resolution resolution in Screen.resolutions)
		{
			if (resolution.smethod_22(landscape))
			{
				resolutions.Add(new EftResolution(resolution));
			}
		}
	}

	// Token: 0x06009D6F RID: 40303 RVA: 0x004D95C8 File Offset: 0x004D77C8
	public static void smethod_25(this HashSet<EftResolution> resolutions, bool landscape)
	{
		Display display = Class1826.smethod_10();
		foreach (Resolution resolution in Screen.resolutions)
		{
			if (resolution.width <= display.systemWidth && resolution.height <= display.systemHeight && resolution.smethod_22(landscape))
			{
				resolutions.Add(new EftResolution(resolution));
			}
		}
	}

	// Token: 0x06009D70 RID: 40304 RVA: 0x004D962C File Offset: 0x004D782C
	public static void smethod_26(this HashSet<EftResolution> resolutions, bool landscape)
	{
		RectInt workArea = Screen.mainWindowDisplayInfo.workArea;
		Vector2Int vector2Int = Class1826.smethod_0();
		int num = workArea.width - vector2Int.x;
		int num2 = workArea.height - vector2Int.y;
		foreach (Resolution resolution in Screen.resolutions)
		{
			int num3 = resolution.width;
			if (num3 >= num)
			{
				num3 = num;
			}
			int num4 = resolution.height;
			if (num4 >= num2)
			{
				num4 = num2;
			}
			if (Class1826.smethod_23(num3, num4, landscape))
			{
				resolutions.Add(new EftResolution(num3, num4));
			}
		}
		resolutions.smethod_27(workArea);
	}

	// Token: 0x06009D71 RID: 40305 RVA: 0x004D96D8 File Offset: 0x004D78D8
	public static void smethod_27(this HashSet<EftResolution> resolutions, in RectInt workArea)
	{
		RectInt rectInt = workArea;
		int width = rectInt.width;
		rectInt = workArea;
		EftResolution item = new EftResolution(width, rectInt.height);
		Vector2Int vector2Int = Class1826.smethod_0();
		if (vector2Int.x >= 0 && vector2Int.y >= 0)
		{
			item.Width -= vector2Int.x;
			item.Height -= vector2Int.y;
		}
		resolutions.Add(item);
	}

	// Token: 0x04007F9E RID: 32670
	[NonSerialized]
	public const int Int_0 = 800;

	// Token: 0x04007F9F RID: 32671
	[NonSerialized]
	public const int Int_1 = 600;

	// Token: 0x04007FA0 RID: 32672
	[NonSerialized]
	public static List<DisplayInfo> List_0 = new List<DisplayInfo>();

	// Token: 0x02002CC6 RID: 11462
	public abstract class Class1827
	{
		// Token: 0x060131D3 RID: 78291 RVA: 0x006B376C File Offset: 0x006B196C
		public static Vector2Int smethod_0()
		{
			IntPtr activeWindow = Class1826.Class1827.GetActiveWindow();
			Class1826.Class1827.Struct584 @struct = default(Class1826.Class1827.Struct584);
			if (!Class1826.Class1827.GetWindowRect(activeWindow, ref @struct))
			{
				throw new ApplicationException("GetWindowRect");
			}
			Class1826.Class1827.Struct584 struct2 = default(Class1826.Class1827.Struct584);
			if (!Class1826.Class1827.GetClientRect(activeWindow, ref struct2))
			{
				throw new ApplicationException("GetClientRect");
			}
			Vector2Int vector2Int = new Vector2Int(@struct.right - @struct.left, @struct.bottom - @struct.top);
			Vector2Int vector2Int2 = new Vector2Int(struct2.right - struct2.left, struct2.bottom - struct2.top);
			return new Vector2Int(vector2Int.x - vector2Int2.x, vector2Int.y - vector2Int2.y);
		}

		// Token: 0x060131D4 RID: 78292
		[DllImport("user32.dll")]
		public static extern IntPtr GetActiveWindow();

		// Token: 0x060131D5 RID: 78293
		[DllImport("user32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern bool GetWindowRect(IntPtr hWnd, ref Class1826.Class1827.Struct584 rect);

		// Token: 0x060131D6 RID: 78294
		[DllImport("user32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern bool GetClientRect(IntPtr hWnd, ref Class1826.Class1827.Struct584 rect);

		// Token: 0x02003A82 RID: 14978
		public struct Struct584
		{
			// Token: 0x04012B55 RID: 76629
			public int left;

			// Token: 0x04012B56 RID: 76630
			public int top;

			// Token: 0x04012B57 RID: 76631
			public int right;

			// Token: 0x04012B58 RID: 76632
			public int bottom;
		}
	}

	// Token: 0x02002CC7 RID: 11463
	[CompilerGenerated]
	[Serializable]
	public class Class1828
	{
		// Token: 0x060131D9 RID: 78297 RVA: 0x00247ACC File Offset: 0x00245CCC
		public EftResolution method_0(EftResolution resolution)
		{
			return resolution;
		}

		// Token: 0x060131DA RID: 78298 RVA: 0x00247ACF File Offset: 0x00245CCF
		public EftResolution method_1(EftResolution r)
		{
			return r;
		}

		// Token: 0x0400FBA0 RID: 64416
		public static readonly Class1826.Class1828 class1828_0 = new Class1826.Class1828();

		// Token: 0x0400FBA1 RID: 64417
		public static Func<EftResolution, EftResolution> func_0;

		// Token: 0x0400FBA2 RID: 64418
		public static Func<EftResolution, EftResolution> func_1;
	}

	// Token: 0x02002CC8 RID: 11464
	[CompilerGenerated]
	public class Class1829
	{
		// Token: 0x060131DC RID: 78300 RVA: 0x00247ADA File Offset: 0x00245CDA
		public bool method_0(EftResolution resolution)
		{
			return resolution.Width <= this.systemWidth && resolution.Height <= this.systemHeight;
		}

		// Token: 0x0400FBA3 RID: 64419
		public int systemWidth;

		// Token: 0x0400FBA4 RID: 64420
		public int systemHeight;
	}
}
