using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x020005FF RID: 1535
public class GClass759 : ObjectInHandsAnimator
{
	// Token: 0x06003389 RID: 13193 RVA: 0x00198F62 File Offset: 0x00197162
	public void SetFire(bool fire)
	{
		WeaponAnimationSpeedControllerClass.SetFire(base.Animator, fire);
	}

	// Token: 0x0600338A RID: 13194 RVA: 0x00198F70 File Offset: 0x00197170
	public void SetAltFire(bool altFire)
	{
		WeaponAnimationSpeedControllerClass.SetAltFire(base.Animator, altFire);
	}

	// Token: 0x0600338B RID: 13195 RVA: 0x00198F7E File Offset: 0x0019717E
	public void SetIdleVar(float idleVar)
	{
		WeaponAnimationSpeedControllerClass.SetIdleVar(base.Animator, idleVar);
	}

	// Token: 0x0600338C RID: 13196 RVA: 0x00198F8C File Offset: 0x0019718C
	public void SetFireVar(int fireVarCount)
	{
		WeaponAnimationSpeedControllerClass.SetFireVar(base.Animator, fireVarCount);
	}

	// Token: 0x0600338D RID: 13197 RVA: 0x00198F9A File Offset: 0x0019719A
	public void SetActive(bool active)
	{
		WeaponAnimationSpeedControllerClass.SetActive(base.Animator, active);
	}

	// Token: 0x1400009E RID: 158
	// (add) Token: 0x0600338E RID: 13198 RVA: 0x0033C348 File Offset: 0x0033A548
	// (remove) Token: 0x0600338F RID: 13199 RVA: 0x0033C380 File Offset: 0x0033A580
	public event Action FireEvent
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06003390 RID: 13200 RVA: 0x00198FA8 File Offset: 0x001971A8
	public void Fire()
	{
		Debug.Log("FUCK");
		if (this.action_0 != null)
		{
			this.action_0();
		}
	}

	// Token: 0x06003391 RID: 13201 RVA: 0x00198FC7 File Offset: 0x001971C7
	public void AltFire()
	{
		if (this.action_0 != null)
		{
			this.action_0();
		}
	}

	// Token: 0x06003392 RID: 13202 RVA: 0x00198FDC File Offset: 0x001971DC
	public void QuickFire()
	{
		if (this.action_0 != null)
		{
			this.action_0();
		}
	}

	// Token: 0x04002808 RID: 10248
	[CompilerGenerated]
	private Action action_0;
}
