using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InputSystem;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001228 RID: 4648
public class GClass2304 : Operation<IAssetsManager, InputTree>
{
	// Token: 0x06009244 RID: 37444 RVA: 0x001D9E5A File Offset: 0x001D805A
	public static GClass2304 Execute(bool resetSettings, EUpdateQueue playerUpdateQueue, [CanBeNull] IBundleLock bundleLock, Func<string, Task> bundlesCheck = null)
	{
		GClass2304 gclass = new GClass2304();
		gclass.method_0(resetSettings, playerUpdateQueue, bundleLock, bundlesCheck);
		return gclass;
	}

	// Token: 0x06009245 RID: 37445 RVA: 0x004B40B4 File Offset: 0x004B22B4
	public void method_0(bool resetSettings, EUpdateQueue playerUpdateQueue, [CanBeNull] IBundleLock bundleLock, Func<string, Task> bundlesCheck = null)
	{
		GClass2304.Struct418 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass2304_0 = this;
		@struct.resetSettings = resetSettings;
		@struct.playerUpdateQueue = playerUpdateQueue;
		@struct.bundleLock = bundleLock;
		@struct.bundlesCheck = bundlesCheck;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass2304.Struct418>(ref @struct);
	}

	// Token: 0x06009246 RID: 37446 RVA: 0x001D9E6B File Offset: 0x001D806B
	public static void smethod_0(bool isCursorVisible)
	{
		Cursor.visible = isCursorVisible;
		GClass3746.SetCursorLockMode(isCursorVisible, Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.DisplaySettings.Value.FullScreenMode);
		GClass2304.smethod_1(isCursorVisible);
	}

	// Token: 0x06009247 RID: 37447 RVA: 0x001D9E9D File Offset: 0x001D809D
	public static void smethod_1(bool isCursorVisible)
	{
		GClass3746.SetCursor(isCursorVisible ? ECursorType.Idle : ECursorType.Invisible);
	}

	// Token: 0x06009248 RID: 37448 RVA: 0x004B410C File Offset: 0x004B230C
	public Task method_1()
	{
		GClass2304.Struct420 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2304.Struct420>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009249 RID: 37449 RVA: 0x004B4148 File Offset: 0x004B2348
	public static Task smethod_2()
	{
		GClass2304.Struct419 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2304.Struct419>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x02002AEB RID: 10987
	[CompilerGenerated]
	public class Class1508
	{
		// Token: 0x06012B5E RID: 76638 RVA: 0x00699CE8 File Offset: 0x00697EE8
		public bool method_0(string x)
		{
			foreach (string value in this.excludedBundlesMask)
			{
				if (x.Contains(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400F3C4 RID: 62404
		public List<string> excludedBundlesMask;
	}
}
