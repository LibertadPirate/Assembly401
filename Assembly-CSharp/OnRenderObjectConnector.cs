using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x020008C8 RID: 2248
public class OnRenderObjectConnector : MonoBehaviour
{
	// Token: 0x140000E6 RID: 230
	// (add) Token: 0x060048E3 RID: 18659 RVA: 0x0039C5B4 File Offset: 0x0039A7B4
	// (remove) Token: 0x060048E4 RID: 18660 RVA: 0x0039C5E8 File Offset: 0x0039A7E8
	public static event Action<OnRenderObjectConnector> OnRenderObjectConnectorAdd
	{
		[CompilerGenerated]
		add
		{
			Action<OnRenderObjectConnector> action = OnRenderObjectConnector.action_0;
			Action<OnRenderObjectConnector> action2;
			do
			{
				action2 = action;
				Action<OnRenderObjectConnector> value2 = (Action<OnRenderObjectConnector>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<OnRenderObjectConnector>>(ref OnRenderObjectConnector.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<OnRenderObjectConnector> action = OnRenderObjectConnector.action_0;
			Action<OnRenderObjectConnector> action2;
			do
			{
				action2 = action;
				Action<OnRenderObjectConnector> value2 = (Action<OnRenderObjectConnector>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<OnRenderObjectConnector>>(ref OnRenderObjectConnector.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000E7 RID: 231
	// (add) Token: 0x060048E5 RID: 18661 RVA: 0x0039C61C File Offset: 0x0039A81C
	// (remove) Token: 0x060048E6 RID: 18662 RVA: 0x0039C650 File Offset: 0x0039A850
	public static event Action<OnRenderObjectConnector> OnRenderObjectConnectorRemove
	{
		[CompilerGenerated]
		add
		{
			Action<OnRenderObjectConnector> action = OnRenderObjectConnector.action_1;
			Action<OnRenderObjectConnector> action2;
			do
			{
				action2 = action;
				Action<OnRenderObjectConnector> value2 = (Action<OnRenderObjectConnector>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<OnRenderObjectConnector>>(ref OnRenderObjectConnector.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<OnRenderObjectConnector> action = OnRenderObjectConnector.action_1;
			Action<OnRenderObjectConnector> action2;
			do
			{
				action2 = action;
				Action<OnRenderObjectConnector> value2 = (Action<OnRenderObjectConnector>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<OnRenderObjectConnector>>(ref OnRenderObjectConnector.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x060048E7 RID: 18663 RVA: 0x001A8508 File Offset: 0x001A6708
	public virtual void Start()
	{
		Action<OnRenderObjectConnector> action = OnRenderObjectConnector.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x060048E8 RID: 18664 RVA: 0x001A851A File Offset: 0x001A671A
	public virtual void OnDestroy()
	{
		Action<OnRenderObjectConnector> action = OnRenderObjectConnector.action_1;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x060048E9 RID: 18665 RVA: 0x001A852C File Offset: 0x001A672C
	public virtual void ManualOnRenderObject(Camera currentCamera)
	{
	}

	// Token: 0x04003E80 RID: 16000
	[CompilerGenerated]
	private static Action<OnRenderObjectConnector> action_0;

	// Token: 0x04003E81 RID: 16001
	[CompilerGenerated]
	private static Action<OnRenderObjectConnector> action_1;
}
