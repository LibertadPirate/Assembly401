using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000950 RID: 2384
[ExecuteInEditMode]
public class FollowerCullingObject : CullingObject
{
	// Token: 0x140000F4 RID: 244
	// (add) Token: 0x06004D77 RID: 19831 RVA: 0x003B5E20 File Offset: 0x003B4020
	// (remove) Token: 0x06004D78 RID: 19832 RVA: 0x003B5E58 File Offset: 0x003B4058
	public event Action<bool> OnVisibilityChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06004D79 RID: 19833 RVA: 0x001AB921 File Offset: 0x001A9B21
	public void Init(Func<Transform> transformGetter)
	{
		this.func_0 = transformGetter;
	}

	// Token: 0x06004D7A RID: 19834 RVA: 0x001AB92A File Offset: 0x001A9B2A
	public void SetParams(float radius, Vector3 shift, float cullDistance)
	{
		base.Radius = radius;
		base.Shift = shift;
		this.CullDistance = cullDistance;
		if (CullingManager.Instance != null)
		{
			CullingManager.Instance.UpdateSphere(this);
		}
	}

	// Token: 0x06004D7B RID: 19835 RVA: 0x001AB959 File Offset: 0x001A9B59
	public override Transform GetTransform()
	{
		return this.func_0();
	}

	// Token: 0x06004D7C RID: 19836 RVA: 0x001AB966 File Offset: 0x001A9B66
	public override void SetVisibility(bool isVisible)
	{
		if (base.IsVisible == isVisible)
		{
			return;
		}
		base.SetVisibility(isVisible);
		Action<bool> action = this.action_0;
		if (action != null)
		{
			action(isVisible);
		}
		if (CullingManager.Instance != null)
		{
			CullingManager.Instance.UpdateSphere(this);
		}
	}

	// Token: 0x040044B6 RID: 17590
	[CompilerGenerated]
	private Action<bool> action_0;

	// Token: 0x040044B7 RID: 17591
	private Func<Transform> func_0;
}
