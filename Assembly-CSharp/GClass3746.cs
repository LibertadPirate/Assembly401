using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.UI;
using UnityEngine;

// Token: 0x02001DD2 RID: 7634
public abstract class GClass3746
{
	// Token: 0x140003CB RID: 971
	// (add) Token: 0x0600EA15 RID: 59925 RVA: 0x005B86BC File Offset: 0x005B68BC
	// (remove) Token: 0x0600EA16 RID: 59926 RVA: 0x005B86F0 File Offset: 0x005B68F0
	public static event Action LockModeChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = GClass3746.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass3746.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GClass3746.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass3746.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700281F RID: 10271
	// (get) Token: 0x0600EA17 RID: 59927 RVA: 0x002145D9 File Offset: 0x002127D9
	// (set) Token: 0x0600EA18 RID: 59928 RVA: 0x002145E0 File Offset: 0x002127E0
	public static ECursorType PreviousType { get; set; }

	// Token: 0x0600EA19 RID: 59929 RVA: 0x005B8724 File Offset: 0x005B6924
	public static Task Init()
	{
		GClass3746.Struct1033 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3746.Struct1033>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600EA1A RID: 59930 RVA: 0x002145E8 File Offset: 0x002127E8
	public static void SetDefaultCursor(ECursorType type)
	{
		if (GClass3746.EcursorType_0 == type)
		{
			return;
		}
		GClass3746.EcursorType_0 = type;
		if (GClass3746.PreviousType == ECursorType.Idle)
		{
			GClass3746.SetCursor(ECursorType.Idle);
		}
	}

	// Token: 0x0600EA1B RID: 59931 RVA: 0x00214606 File Offset: 0x00212806
	public static void SetCursor(ECursorType type)
	{
		if (GClass3746.Dictionary_0 == null)
		{
			return;
		}
		GClass3746.PreviousType = type;
		if (type == ECursorType.Idle)
		{
			type = GClass3746.EcursorType_0;
		}
		if (GClass3746.EcursorType_1 == type)
		{
			return;
		}
		GClass3746.EcursorType_1 = type;
		GClass3746.smethod_0(GClass3746.Dictionary_0[type]);
	}

	// Token: 0x0600EA1C RID: 59932 RVA: 0x00214641 File Offset: 0x00212841
	public static void smethod_0(GClass3746.Class2810 cursor)
	{
		Cursor.SetCursor(cursor.Texture, cursor.HotSpot, CursorMode.Auto);
	}

	// Token: 0x0600EA1D RID: 59933 RVA: 0x00214655 File Offset: 0x00212855
	public static void SetCursorLockMode(bool cursorVisible, FullScreenMode fullscreenMode)
	{
		Cursor.lockState = (cursorVisible ? ((fullscreenMode == FullScreenMode.Windowed) ? CursorLockMode.None : CursorLockMode.Confined) : CursorLockMode.Locked);
		Action action = GClass3746.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600EA1E RID: 59934 RVA: 0x00214679 File Offset: 0x00212879
	public static bool IsLockedState(CursorLockMode lockMode)
	{
		return lockMode == CursorLockMode.Locked || lockMode == CursorLockMode.Confined;
	}

	// Token: 0x0400B197 RID: 45463
	[CompilerGenerated]
	private static Action action_0;

	// Token: 0x0400B198 RID: 45464
	[NonSerialized]
	public static Dictionary<ECursorType, GClass3746.Class2810> Dictionary_0;

	// Token: 0x0400B199 RID: 45465
	[NonSerialized]
	public static ECursorType EcursorType_0;

	// Token: 0x0400B19A RID: 45466
	[NonSerialized]
	public static ECursorType EcursorType_1;

	// Token: 0x0400B19B RID: 45467
	[CompilerGenerated]
	[NonSerialized]
	public static ECursorType EcursorType_2;

	// Token: 0x02003432 RID: 13362
	public class Class2810
	{
		// Token: 0x170033E3 RID: 13283
		// (get) Token: 0x06014AFB RID: 84731 RVA: 0x00258847 File Offset: 0x00256A47
		// (set) Token: 0x06014AFC RID: 84732 RVA: 0x0025884F File Offset: 0x00256A4F
		public Texture2D Texture { get; set; }

		// Token: 0x06014AFD RID: 84733 RVA: 0x006F8F70 File Offset: 0x006F7170
		public Class2810(string path, Vector2 hotSpot)
		{
			this.HotSpot = hotSpot;
			ResourceRequest resourceRequest = Resources.LoadAsync<Texture2D>(path);
			this.LoadingTask = resourceRequest.Await();
			this.method_0(resourceRequest).HandleExceptions();
		}

		// Token: 0x06014AFE RID: 84734 RVA: 0x006F8FAC File Offset: 0x006F71AC
		public Task method_0(ResourceRequest resource)
		{
			GClass3746.Class2810.Struct1032 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class2810_0 = this;
			@struct.resource = resource;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GClass3746.Class2810.Struct1032>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x040115F2 RID: 71154
		[CompilerGenerated]
		[NonSerialized]
		public Texture2D Texture2D_0;

		// Token: 0x040115F3 RID: 71155
		public readonly Vector2 HotSpot;

		// Token: 0x040115F4 RID: 71156
		public readonly Task LoadingTask;
	}
}
