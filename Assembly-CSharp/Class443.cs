using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;
using NLog;

// Token: 0x02000664 RID: 1636
public class Class443
{
	// Token: 0x1700091B RID: 2331
	// (get) Token: 0x060036EC RID: 14060 RVA: 0x0019B412 File Offset: 0x00199612
	[CanBeNull]
	public static GInterface29 Controller
	{
		get
		{
			if (!(Singleton<GameWorld>.Instance != null))
			{
				return null;
			}
			return Singleton<GameWorld>.Instance.GInterface29_0;
		}
	}

	// Token: 0x140000B3 RID: 179
	// (add) Token: 0x060036ED RID: 14061 RVA: 0x003478B0 File Offset: 0x00345AB0
	// (remove) Token: 0x060036EE RID: 14062 RVA: 0x003478E4 File Offset: 0x00345AE4
	public static event Action<GInterface29> OnInitialized
	{
		[CompilerGenerated]
		add
		{
			Action<GInterface29> action = Class443.action_0;
			Action<GInterface29> action2;
			do
			{
				action2 = action;
				Action<GInterface29> value2 = (Action<GInterface29>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GInterface29>>(ref Class443.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GInterface29> action = Class443.action_0;
			Action<GInterface29> action2;
			do
			{
				action2 = action;
				Action<GInterface29> value2 = (Action<GInterface29>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GInterface29>>(ref Class443.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700091C RID: 2332
	// (get) Token: 0x060036EF RID: 14063 RVA: 0x0019B42D File Offset: 0x0019962D
	public static LoggerClass Logger { get; } = new Class443.Class388(LoggerMode.Add);

	// Token: 0x060036F0 RID: 14064 RVA: 0x0019B434 File Offset: 0x00199634
	public static void smethod_0(GInterface29 controller)
	{
		Action<GInterface29> action = Class443.action_0;
		if (action == null)
		{
			return;
		}
		action(controller);
	}

	// Token: 0x04002B87 RID: 11143
	[CompilerGenerated]
	private static Action<GInterface29> action_0;

	// Token: 0x04002B88 RID: 11144
	[CompilerGenerated]
	[NonSerialized]
	public static LoggerClass LoggerClass;

	// Token: 0x020023F5 RID: 9205
	public class Class388 : LoggerClass
	{
		// Token: 0x060112C7 RID: 70343 RVA: 0x0023298E File Offset: 0x00230B8E
		public Class388(LoggerMode mode) : base(LogManager.GetLogger("seasons"), mode, false)
		{
		}
	}
}
