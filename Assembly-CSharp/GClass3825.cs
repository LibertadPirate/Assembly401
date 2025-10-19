using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001F49 RID: 8009
public abstract class GClass3825
{
	// Token: 0x14000409 RID: 1033
	// (add) Token: 0x0600F70D RID: 63245 RVA: 0x005EC71C File Offset: 0x005EA91C
	// (remove) Token: 0x0600F70E RID: 63246 RVA: 0x005EC750 File Offset: 0x005EA950
	public static event Action OnResolutionChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = GClass3825.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass3825.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GClass3825.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass3825.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600F70F RID: 63247 RVA: 0x0021E8E3 File Offset: 0x0021CAE3
	public static void Start()
	{
		GClass3825.Bool_0 = true;
		GClass3825.smethod_0().HandleExceptions();
		GClass3825.smethod_1().HandleExceptions();
	}

	// Token: 0x0600F710 RID: 63248 RVA: 0x0021E8FF File Offset: 0x0021CAFF
	public static void Stop()
	{
		GClass3825.Bool_0 = false;
	}

	// Token: 0x0600F711 RID: 63249 RVA: 0x005EC784 File Offset: 0x005EA984
	public static Task smethod_0()
	{
		GClass3825.Struct1165 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3825.Struct1165>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x1700296E RID: 10606
	// (get) Token: 0x0600F712 RID: 63250 RVA: 0x005EC7C0 File Offset: 0x005EA9C0
	public static float Single_0
	{
		get
		{
			Vector2 vector = new Vector2((float)Screen.width, (float)Screen.height);
			float a = Mathf.Log(vector.x / 1920f, 2f);
			float b = Mathf.Log(vector.y / 1080f, 2f);
			float p = Mathf.Lerp(a, b, 1f);
			return Mathf.Pow(2f, p);
		}
	}

	// Token: 0x0600F713 RID: 63251 RVA: 0x005EC824 File Offset: 0x005EAA24
	public static Task smethod_1()
	{
		GClass3825.Struct1164 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3825.Struct1164>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600F714 RID: 63252 RVA: 0x0021E907 File Offset: 0x0021CB07
	public static void Register(CanvasScaler scaler)
	{
		if (!GClass3825.HashSet_0.Add(scaler))
		{
			Debug.LogError("<b>Canvas scaler.</b> Somehow you have two equal canvas scaler in the list.");
			return;
		}
		GClass3825.smethod_2(scaler);
	}

	// Token: 0x0600F715 RID: 63253 RVA: 0x0021E927 File Offset: 0x0021CB27
	public static Vector2 ScaledPosition(Vector2 position)
	{
		return position / GClass3825.Single_0;
	}

	// Token: 0x0600F716 RID: 63254 RVA: 0x0021E934 File Offset: 0x0021CB34
	public static void Unregister(CanvasScaler scaler)
	{
		GClass3825.HashSet_0.Remove(scaler);
	}

	// Token: 0x0600F717 RID: 63255 RVA: 0x0021E942 File Offset: 0x0021CB42
	public static void smethod_2(CanvasScaler scaler)
	{
		scaler.SetCanvasRestriction(GClass3825.Float_0);
	}

	// Token: 0x0400BD49 RID: 48457
	[NonSerialized]
	public const int Int_0 = 1920;

	// Token: 0x0400BD4A RID: 48458
	[NonSerialized]
	public const int Int_1 = 1080;

	// Token: 0x0400BD4B RID: 48459
	[CompilerGenerated]
	private static Action action_0;

	// Token: 0x0400BD4C RID: 48460
	[NonSerialized]
	public static int Int_2 = 1920;

	// Token: 0x0400BD4D RID: 48461
	[NonSerialized]
	public static int Int_3 = 1080;

	// Token: 0x0400BD4E RID: 48462
	[NonSerialized]
	public static float Float_0 = 1f;

	// Token: 0x0400BD4F RID: 48463
	[NonSerialized]
	public static HashSet<CanvasScaler> HashSet_0 = new HashSet<CanvasScaler>();

	// Token: 0x0400BD50 RID: 48464
	[NonSerialized]
	public static bool Bool_0;
}
