using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x0200074E RID: 1870
[Obsolete]
public class AnimatorEventReceiver : MonoBehaviour
{
	// Token: 0x140000C0 RID: 192
	// (add) Token: 0x06003E16 RID: 15894 RVA: 0x003658F4 File Offset: 0x00363AF4
	// (remove) Token: 0x06003E17 RID: 15895 RVA: 0x0036592C File Offset: 0x00363B2C
	public event Action OnFire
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

	// Token: 0x140000C1 RID: 193
	// (add) Token: 0x06003E18 RID: 15896 RVA: 0x00365964 File Offset: 0x00363B64
	// (remove) Token: 0x06003E19 RID: 15897 RVA: 0x0036599C File Offset: 0x00363B9C
	public event Action<int> OnChangeFireMode
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = this.action_1;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = this.action_1;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000C2 RID: 194
	// (add) Token: 0x06003E1A RID: 15898 RVA: 0x003659D4 File Offset: 0x00363BD4
	// (remove) Token: 0x06003E1B RID: 15899 RVA: 0x00365A0C File Offset: 0x00363C0C
	public event Action OnDelAmmoChamber
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000C3 RID: 195
	// (add) Token: 0x06003E1C RID: 15900 RVA: 0x00365A44 File Offset: 0x00363C44
	// (remove) Token: 0x06003E1D RID: 15901 RVA: 0x00365A7C File Offset: 0x00363C7C
	public event Action OnDelAmmoFromMag
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000C4 RID: 196
	// (add) Token: 0x06003E1E RID: 15902 RVA: 0x00365AB4 File Offset: 0x00363CB4
	// (remove) Token: 0x06003E1F RID: 15903 RVA: 0x00365AEC File Offset: 0x00363CEC
	public event Action OnShellEject
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000C5 RID: 197
	// (add) Token: 0x06003E20 RID: 15904 RVA: 0x00365B24 File Offset: 0x00363D24
	// (remove) Token: 0x06003E21 RID: 15905 RVA: 0x00365B5C File Offset: 0x00363D5C
	public event Action OnAddAmmoInChamber
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000C6 RID: 198
	// (add) Token: 0x06003E22 RID: 15906 RVA: 0x00365B94 File Offset: 0x00363D94
	// (remove) Token: 0x06003E23 RID: 15907 RVA: 0x00365BCC File Offset: 0x00363DCC
	public event Action OnOnBoltCatch
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_6;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_6;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000C7 RID: 199
	// (add) Token: 0x06003E24 RID: 15908 RVA: 0x00365C04 File Offset: 0x00363E04
	// (remove) Token: 0x06003E25 RID: 15909 RVA: 0x00365C3C File Offset: 0x00363E3C
	public event Action OnOffBoltCatch
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_7;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_7;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000C8 RID: 200
	// (add) Token: 0x06003E26 RID: 15910 RVA: 0x00365C74 File Offset: 0x00363E74
	// (remove) Token: 0x06003E27 RID: 15911 RVA: 0x00365CAC File Offset: 0x00363EAC
	public event Action OnMagOut
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_8;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_8;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000C9 RID: 201
	// (add) Token: 0x06003E28 RID: 15912 RVA: 0x00365CE4 File Offset: 0x00363EE4
	// (remove) Token: 0x06003E29 RID: 15913 RVA: 0x00365D1C File Offset: 0x00363F1C
	public event Action OnMagIn
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_9;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_9;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06003E2A RID: 15914 RVA: 0x001A0D51 File Offset: 0x0019EF51
	public void FiringBullet()
	{
		if (this.action_0 != null)
		{
			this.action_0();
		}
		Debug.Log("FIRE");
	}

	// Token: 0x06003E2B RID: 15915 RVA: 0x001A0D70 File Offset: 0x0019EF70
	public void DelAmmoChamber()
	{
		if (this.action_2 != null)
		{
			this.action_2();
		}
	}

	// Token: 0x06003E2C RID: 15916 RVA: 0x001A0D85 File Offset: 0x0019EF85
	public void ShellEject()
	{
		if (this.action_4 != null)
		{
			this.action_4();
		}
	}

	// Token: 0x06003E2D RID: 15917 RVA: 0x001A0D9A File Offset: 0x0019EF9A
	public void DelAmmoFromMag()
	{
		if (this.action_3 != null)
		{
			this.action_3();
		}
	}

	// Token: 0x06003E2E RID: 15918 RVA: 0x001A0DAF File Offset: 0x0019EFAF
	public void AddAmmoInChamber()
	{
		if (this.action_5 != null)
		{
			this.action_5();
		}
	}

	// Token: 0x06003E2F RID: 15919 RVA: 0x001A0DC4 File Offset: 0x0019EFC4
	public void OnBoltCatch()
	{
		if (this.action_6 != null)
		{
			this.action_6();
		}
	}

	// Token: 0x06003E30 RID: 15920 RVA: 0x001A0DD9 File Offset: 0x0019EFD9
	public void OffBoltCatch()
	{
		if (this.action_7 != null)
		{
			this.action_7();
		}
	}

	// Token: 0x06003E31 RID: 15921 RVA: 0x001A0DEE File Offset: 0x0019EFEE
	public void SetFiremode1()
	{
		if (this.action_1 != null)
		{
			this.action_1(1);
		}
	}

	// Token: 0x06003E32 RID: 15922 RVA: 0x001A0E04 File Offset: 0x0019F004
	public void SetFiremode0()
	{
		if (this.action_1 != null)
		{
			this.action_1(0);
		}
	}

	// Token: 0x06003E33 RID: 15923 RVA: 0x001A0E1A File Offset: 0x0019F01A
	public void MagOut()
	{
		if (this.action_8 != null)
		{
			this.action_8();
		}
	}

	// Token: 0x06003E34 RID: 15924 RVA: 0x001A0E2F File Offset: 0x0019F02F
	public void MagIn()
	{
		if (this.action_9 != null)
		{
			this.action_9();
		}
	}

	// Token: 0x0400328A RID: 12938
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400328B RID: 12939
	[CompilerGenerated]
	private Action<int> action_1;

	// Token: 0x0400328C RID: 12940
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x0400328D RID: 12941
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x0400328E RID: 12942
	[CompilerGenerated]
	private Action action_4;

	// Token: 0x0400328F RID: 12943
	[CompilerGenerated]
	private Action action_5;

	// Token: 0x04003290 RID: 12944
	[CompilerGenerated]
	private Action action_6;

	// Token: 0x04003291 RID: 12945
	[CompilerGenerated]
	private Action action_7;

	// Token: 0x04003292 RID: 12946
	[CompilerGenerated]
	private Action action_8;

	// Token: 0x04003293 RID: 12947
	[CompilerGenerated]
	private Action action_9;
}
