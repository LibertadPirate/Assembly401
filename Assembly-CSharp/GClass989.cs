using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000938 RID: 2360
public abstract class GClass989
{
	// Token: 0x17000B33 RID: 2867
	// (get) Token: 0x06004C6C RID: 19564 RVA: 0x001AAD2F File Offset: 0x001A8F2F
	// (set) Token: 0x06004C6D RID: 19565 RVA: 0x001AAD36 File Offset: 0x001A8F36
	public static Vector2 Size { get; set; }

	// Token: 0x17000B34 RID: 2868
	// (get) Token: 0x06004C6E RID: 19566 RVA: 0x001AAD3E File Offset: 0x001A8F3E
	// (set) Token: 0x06004C6F RID: 19567 RVA: 0x001AAD45 File Offset: 0x001A8F45
	public static Rect Rect { get; set; }

	// Token: 0x17000B35 RID: 2869
	// (get) Token: 0x06004C70 RID: 19568 RVA: 0x001AAD4D File Offset: 0x001A8F4D
	// (set) Token: 0x06004C71 RID: 19569 RVA: 0x001AAD54 File Offset: 0x001A8F54
	public static int Width { get; set; }

	// Token: 0x17000B36 RID: 2870
	// (get) Token: 0x06004C72 RID: 19570 RVA: 0x001AAD5C File Offset: 0x001A8F5C
	// (set) Token: 0x06004C73 RID: 19571 RVA: 0x001AAD63 File Offset: 0x001A8F63
	public static int Height { get; set; }

	// Token: 0x140000F0 RID: 240
	// (add) Token: 0x06004C74 RID: 19572 RVA: 0x003B1B58 File Offset: 0x003AFD58
	// (remove) Token: 0x06004C75 RID: 19573 RVA: 0x003B1B8C File Offset: 0x003AFD8C
	public static event Action OnScreenChange
	{
		[CompilerGenerated]
		add
		{
			Action action = GClass989.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass989.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GClass989.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass989.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06004C76 RID: 19574 RVA: 0x003B1BC0 File Offset: 0x003AFDC0
	public static void Check()
	{
		if (GClass989.Width != Screen.width || GClass989.Height != Screen.height)
		{
			GClass989.Width = Screen.width;
			GClass989.Height = Screen.height;
			GClass989.Size = new Vector2((float)GClass989.Width, (float)GClass989.Height);
			GClass989.Rect = new Rect(0f, 0f, (float)GClass989.Width, (float)GClass989.Height);
			GClass989.action_0();
		}
	}

	// Token: 0x040043C4 RID: 17348
	[CompilerGenerated]
	[NonSerialized]
	public static Vector2 Vector2_0;

	// Token: 0x040043C5 RID: 17349
	[CompilerGenerated]
	[NonSerialized]
	public static Rect Rect_0;

	// Token: 0x040043C6 RID: 17350
	[CompilerGenerated]
	[NonSerialized]
	public static int Int_0;

	// Token: 0x040043C7 RID: 17351
	[CompilerGenerated]
	[NonSerialized]
	public static int Int_1;

	// Token: 0x040043C8 RID: 17352
	[CompilerGenerated]
	private static Action action_0 = new Action(GClass989.Class681.class681_0.method_0);

	// Token: 0x020025C7 RID: 9671
	[CompilerGenerated]
	[Serializable]
	public class Class681
	{
		// Token: 0x060117FA RID: 71674 RVA: 0x0023614A File Offset: 0x0023434A
		public void method_0()
		{
		}

		// Token: 0x0400DDF8 RID: 56824
		public static readonly GClass989.Class681 class681_0 = new GClass989.Class681();
	}
}
