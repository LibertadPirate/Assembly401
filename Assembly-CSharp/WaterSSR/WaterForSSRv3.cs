using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace WaterSSR
{
	// Token: 0x02000991 RID: 2449
	[ExecuteInEditMode]
	[GAttribute8(20001)]
	public class WaterForSSRv3 : MonoBehaviour
	{
		// Token: 0x140000F7 RID: 247
		// (add) Token: 0x06005033 RID: 20531 RVA: 0x003C78F0 File Offset: 0x003C5AF0
		// (remove) Token: 0x06005034 RID: 20532 RVA: 0x003C7924 File Offset: 0x003C5B24
		public static event Action<WaterForSSRv3> OnAdd
		{
			[CompilerGenerated]
			add
			{
				Action<WaterForSSRv3> action = WaterForSSRv3.action_0;
				Action<WaterForSSRv3> action2;
				do
				{
					action2 = action;
					Action<WaterForSSRv3> value2 = (Action<WaterForSSRv3>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<WaterForSSRv3>>(ref WaterForSSRv3.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<WaterForSSRv3> action = WaterForSSRv3.action_0;
				Action<WaterForSSRv3> action2;
				do
				{
					action2 = action;
					Action<WaterForSSRv3> value2 = (Action<WaterForSSRv3>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<WaterForSSRv3>>(ref WaterForSSRv3.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140000F8 RID: 248
		// (add) Token: 0x06005035 RID: 20533 RVA: 0x003C7958 File Offset: 0x003C5B58
		// (remove) Token: 0x06005036 RID: 20534 RVA: 0x003C798C File Offset: 0x003C5B8C
		public static event Action<WaterForSSRv3> OnRemove
		{
			[CompilerGenerated]
			add
			{
				Action<WaterForSSRv3> action = WaterForSSRv3.action_1;
				Action<WaterForSSRv3> action2;
				do
				{
					action2 = action;
					Action<WaterForSSRv3> value2 = (Action<WaterForSSRv3>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<WaterForSSRv3>>(ref WaterForSSRv3.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<WaterForSSRv3> action = WaterForSSRv3.action_1;
				Action<WaterForSSRv3> action2;
				do
				{
					action2 = action;
					Action<WaterForSSRv3> value2 = (Action<WaterForSSRv3>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<WaterForSSRv3>>(ref WaterForSSRv3.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06005037 RID: 20535 RVA: 0x001AD606 File Offset: 0x001AB806
		public WaterSettings Settings
		{
			get
			{
				return this._settings;
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06005038 RID: 20536 RVA: 0x001AD60E File Offset: 0x001AB80E
		public WaterObject[] Targets
		{
			get
			{
				return this._targets;
			}
		}

		// Token: 0x06005039 RID: 20537 RVA: 0x001AD616 File Offset: 0x001AB816
		public void Awake()
		{
			this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		}

		// Token: 0x0600503A RID: 20538 RVA: 0x001AD623 File Offset: 0x001AB823
		public void OnEnable()
		{
			Action<WaterForSSRv3> action = WaterForSSRv3.action_0;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x0600503B RID: 20539 RVA: 0x003C79C0 File Offset: 0x003C5BC0
		public void OnValidate()
		{
			this._settings.Validate();
			foreach (WaterObject waterObject in this.Targets)
			{
				if (!(waterObject.Filter == null))
				{
					waterObject.Renderer = waterObject.Filter.GetComponent<MeshRenderer>();
					if (waterObject.Renderer == null)
					{
						Debug.LogError(string.Format("Water Object {0} MUST have a {1} component", waterObject.Filter, "MeshRenderer"), waterObject.Filter);
						waterObject.Filter = null;
						waterObject.GameObject = null;
					}
					else
					{
						waterObject.GameObject = waterObject.Renderer.gameObject;
					}
				}
			}
		}

		// Token: 0x0600503C RID: 20540 RVA: 0x001AD635 File Offset: 0x001AB835
		public void OnDisable()
		{
			Action<WaterForSSRv3> action = WaterForSSRv3.action_1;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x0600503D RID: 20541 RVA: 0x003C7A60 File Offset: 0x003C5C60
		public MaterialPropertyBlock GetSettingsBlock()
		{
			if (this.materialPropertyBlock_0 == null)
			{
				this.materialPropertyBlock_0 = new MaterialPropertyBlock();
			}
			if (this._settings.IsDirty)
			{
				this.materialPropertyBlock_0.Clear();
				this._settings.Update(this.materialPropertyBlock_0);
			}
			this._settings.Wet(this.materialPropertyBlock_0);
			return this.materialPropertyBlock_0;
		}

		// Token: 0x040046E4 RID: 18148
		[CompilerGenerated]
		private static Action<WaterForSSRv3> action_0;

		// Token: 0x040046E5 RID: 18149
		[CompilerGenerated]
		private static Action<WaterForSSRv3> action_1;

		// Token: 0x040046E6 RID: 18150
		[SerializeField]
		private WaterSettings _settings = new WaterSettings();

		// Token: 0x040046E7 RID: 18151
		[SerializeField]
		[Space(5f)]
		private WaterObject[] _targets = Array.Empty<WaterObject>();

		// Token: 0x040046E8 RID: 18152
		private MaterialPropertyBlock materialPropertyBlock_0;
	}
}
