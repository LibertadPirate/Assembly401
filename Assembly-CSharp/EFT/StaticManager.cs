using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001215 RID: 4629
	[ExecuteInEditMode]
	public class StaticManager : MonoBehaviour
	{
		// Token: 0x14000226 RID: 550
		// (add) Token: 0x06009138 RID: 37176 RVA: 0x004B0B64 File Offset: 0x004AED64
		// (remove) Token: 0x06009139 RID: 37177 RVA: 0x004B0B9C File Offset: 0x004AED9C
		public event Action StaticUpdate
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

		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x0600913A RID: 37178 RVA: 0x004B0BD4 File Offset: 0x004AEDD4
		public static StaticManager Instance
		{
			get
			{
				if (StaticManager.staticManager_0 != null)
				{
					return StaticManager.staticManager_0;
				}
				StaticManager.staticManager_0 = GClass870.FindUnityObjectOfType<StaticManager>();
				if (StaticManager.staticManager_0 == null)
				{
					StaticManager.staticManager_0 = new GameObject(typeof(StaticManager).ToString()).AddComponent<StaticManager>();
				}
				return StaticManager.staticManager_0;
			}
		}

		// Token: 0x0600913B RID: 37179 RVA: 0x004B0C30 File Offset: 0x004AEE30
		public void Awake()
		{
			if (StaticManager.staticManager_0 != null)
			{
				Debug.LogError("StaticManager duplicate", base.gameObject);
				UnityEngine.Object.DestroyImmediate(this);
			}
			base.gameObject.hideFlags = HideFlags.DontSave;
			StaticManager.staticManager_0 = this;
			StaticManager.staticManager_0.TimerManager = new GClass641();
		}

		// Token: 0x0600913C RID: 37180 RVA: 0x001D93CC File Offset: 0x001D75CC
		public static Coroutine BeginCoroutine(IEnumerator routine)
		{
			return StaticManager.Instance.StartCoroutine(routine);
		}

		// Token: 0x0600913D RID: 37181 RVA: 0x001D93D9 File Offset: 0x001D75D9
		public static void KillCoroutine([CanBeNull] Coroutine routine)
		{
			if (routine != null)
			{
				StaticManager.Instance.StopCoroutine(routine);
			}
		}

		// Token: 0x0600913E RID: 37182 RVA: 0x001D93E9 File Offset: 0x001D75E9
		public static void KillCoroutine([CanBeNull] ref Coroutine routine)
		{
			if (routine == null)
			{
				return;
			}
			StaticManager.Instance.StopCoroutine(routine);
			routine = null;
		}

		// Token: 0x0600913F RID: 37183 RVA: 0x001D93FF File Offset: 0x001D75FF
		public void Update()
		{
			GClass641 timerManager = this.TimerManager;
			if (timerManager != null)
			{
				timerManager.Update();
			}
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06009140 RID: 37184 RVA: 0x001D9422 File Offset: 0x001D7622
		public void OnDestroy()
		{
			this.action_0 = null;
			StaticManager.staticManager_0 = null;
		}

		// Token: 0x040079A9 RID: 31145
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x040079AA RID: 31146
		public GClass641 TimerManager;

		// Token: 0x040079AB RID: 31147
		private static StaticManager staticManager_0;

		// Token: 0x040079AC RID: 31148
		private static bool bool_0;
	}
}
