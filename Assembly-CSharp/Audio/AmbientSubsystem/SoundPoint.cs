using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B25 RID: 2853
	public class SoundPoint : MonoBehaviour, GInterface96
	{
		// Token: 0x1400010C RID: 268
		// (add) Token: 0x06005A9F RID: 23199 RVA: 0x003EF1E4 File Offset: 0x003ED3E4
		// (remove) Token: 0x06005AA0 RID: 23200 RVA: 0x003EF21C File Offset: 0x003ED41C
		public event Action<int> Occupied
		{
			[CompilerGenerated]
			add
			{
				Action<int> action = this.action_0;
				Action<int> action2;
				do
				{
					action2 = action;
					Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<int>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<int> action = this.action_0;
				Action<int> action2;
				do
				{
					action2 = action;
					Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<int>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400010D RID: 269
		// (add) Token: 0x06005AA1 RID: 23201 RVA: 0x003EF254 File Offset: 0x003ED454
		// (remove) Token: 0x06005AA2 RID: 23202 RVA: 0x003EF28C File Offset: 0x003ED48C
		public event Action<int> Released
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

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06005AA3 RID: 23203 RVA: 0x001B4B08 File Offset: 0x001B2D08
		// (set) Token: 0x06005AA4 RID: 23204 RVA: 0x001B4B10 File Offset: 0x001B2D10
		public bool IsOccupied { get; set; }

		// Token: 0x06005AA5 RID: 23205 RVA: 0x001B4B19 File Offset: 0x001B2D19
		public void Occupy()
		{
			Action<int> action = this.action_0;
			if (action != null)
			{
				action(base.GetInstanceID());
			}
			this.IsOccupied = true;
		}

		// Token: 0x06005AA6 RID: 23206 RVA: 0x001B4B39 File Offset: 0x001B2D39
		public void Release()
		{
			this.IsOccupied = false;
			Action<int> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(base.GetInstanceID());
		}

		// Token: 0x04005031 RID: 20529
		[CompilerGenerated]
		private Action<int> action_0;

		// Token: 0x04005032 RID: 20530
		[CompilerGenerated]
		private Action<int> action_1;

		// Token: 0x04005033 RID: 20531
		[CompilerGenerated]
		private bool bool_0;
	}
}
