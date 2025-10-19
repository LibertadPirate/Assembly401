using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.SpeedTree;
using UnityEngine;

namespace EFT.Impostors
{
	// Token: 0x02001544 RID: 5444
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(TreeWind))]
	public class AmplifyImpostorsArrayElement : MonoBehaviour
	{
		// Token: 0x0600ACEA RID: 44266 RVA: 0x0050583C File Offset: 0x00503A3C
		public static bool FilterTreeImposter(Renderer renderer)
		{
			AmplifyImpostorsArrayElement amplifyImpostorsArrayElement;
			return !(renderer == null) && !renderer.gameObject.TryGetComponent<AmplifyImpostorsArrayElement>(out amplifyImpostorsArrayElement);
		}

		// Token: 0x140002A8 RID: 680
		// (add) Token: 0x0600ACEB RID: 44267 RVA: 0x00505864 File Offset: 0x00503A64
		// (remove) Token: 0x0600ACEC RID: 44268 RVA: 0x00505898 File Offset: 0x00503A98
		public static event Action<AmplifyImpostorsArrayElement> AddedEvent
		{
			[CompilerGenerated]
			add
			{
				Action<AmplifyImpostorsArrayElement> action = AmplifyImpostorsArrayElement.action_0;
				Action<AmplifyImpostorsArrayElement> action2;
				do
				{
					action2 = action;
					Action<AmplifyImpostorsArrayElement> value2 = (Action<AmplifyImpostorsArrayElement>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<AmplifyImpostorsArrayElement>>(ref AmplifyImpostorsArrayElement.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<AmplifyImpostorsArrayElement> action = AmplifyImpostorsArrayElement.action_0;
				Action<AmplifyImpostorsArrayElement> action2;
				do
				{
					action2 = action;
					Action<AmplifyImpostorsArrayElement> value2 = (Action<AmplifyImpostorsArrayElement>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<AmplifyImpostorsArrayElement>>(ref AmplifyImpostorsArrayElement.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140002A9 RID: 681
		// (add) Token: 0x0600ACED RID: 44269 RVA: 0x005058CC File Offset: 0x00503ACC
		// (remove) Token: 0x0600ACEE RID: 44270 RVA: 0x00505900 File Offset: 0x00503B00
		public static event Action<AmplifyImpostorsArrayElement> RemovedEvent
		{
			[CompilerGenerated]
			add
			{
				Action<AmplifyImpostorsArrayElement> action = AmplifyImpostorsArrayElement.action_1;
				Action<AmplifyImpostorsArrayElement> action2;
				do
				{
					action2 = action;
					Action<AmplifyImpostorsArrayElement> value2 = (Action<AmplifyImpostorsArrayElement>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<AmplifyImpostorsArrayElement>>(ref AmplifyImpostorsArrayElement.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<AmplifyImpostorsArrayElement> action = AmplifyImpostorsArrayElement.action_1;
				Action<AmplifyImpostorsArrayElement> action2;
				do
				{
					action2 = action;
					Action<AmplifyImpostorsArrayElement> value2 = (Action<AmplifyImpostorsArrayElement>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<AmplifyImpostorsArrayElement>>(ref AmplifyImpostorsArrayElement.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140002AA RID: 682
		// (add) Token: 0x0600ACEF RID: 44271 RVA: 0x00505934 File Offset: 0x00503B34
		// (remove) Token: 0x0600ACF0 RID: 44272 RVA: 0x00505968 File Offset: 0x00503B68
		public static event Action<AmplifyImpostorsArrayElement, bool> EnableChangedEvent
		{
			[CompilerGenerated]
			add
			{
				Action<AmplifyImpostorsArrayElement, bool> action = AmplifyImpostorsArrayElement.action_2;
				Action<AmplifyImpostorsArrayElement, bool> action2;
				do
				{
					action2 = action;
					Action<AmplifyImpostorsArrayElement, bool> value2 = (Action<AmplifyImpostorsArrayElement, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<AmplifyImpostorsArrayElement, bool>>(ref AmplifyImpostorsArrayElement.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<AmplifyImpostorsArrayElement, bool> action = AmplifyImpostorsArrayElement.action_2;
				Action<AmplifyImpostorsArrayElement, bool> action2;
				do
				{
					action2 = action;
					Action<AmplifyImpostorsArrayElement, bool> value2 = (Action<AmplifyImpostorsArrayElement, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<AmplifyImpostorsArrayElement, bool>>(ref AmplifyImpostorsArrayElement.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17001A41 RID: 6721
		// (get) Token: 0x0600ACF1 RID: 44273 RVA: 0x0050599C File Offset: 0x00503B9C
		public GStruct303 ImpostorWind
		{
			get
			{
				if (this.treeWind_0 == null)
				{
					return default(GStruct303);
				}
				TreeWind.Settings settings = this.treeWind_0.settings;
				return new GStruct303
				{
					_ST_WindGlobal = settings.BaseMinWindData._ST_WindGlobal,
					_ST_WindBranchAdherences = settings.BaseMinWindData._ST_WindBranchAdherences
				};
			}
		}

		// Token: 0x0600ACF2 RID: 44274 RVA: 0x001EAE41 File Offset: 0x001E9041
		public void Awake()
		{
			this.treeWind_0 = base.gameObject.GetComponent<TreeWind>();
			Action<AmplifyImpostorsArrayElement> action = AmplifyImpostorsArrayElement.action_0;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x0600ACF3 RID: 44275 RVA: 0x001EAE64 File Offset: 0x001E9064
		public void OnEnable()
		{
			Action<AmplifyImpostorsArrayElement, bool> action = AmplifyImpostorsArrayElement.action_2;
			if (action == null)
			{
				return;
			}
			action(this, true);
		}

		// Token: 0x0600ACF4 RID: 44276 RVA: 0x001EAE77 File Offset: 0x001E9077
		public void OnDisable()
		{
			Action<AmplifyImpostorsArrayElement, bool> action = AmplifyImpostorsArrayElement.action_2;
			if (action == null)
			{
				return;
			}
			action(this, false);
		}

		// Token: 0x0600ACF5 RID: 44277 RVA: 0x001EAE8A File Offset: 0x001E908A
		public void OnDestroy()
		{
			Action<AmplifyImpostorsArrayElement> action = AmplifyImpostorsArrayElement.action_1;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x04008B4C RID: 35660
		[CompilerGenerated]
		private static Action<AmplifyImpostorsArrayElement> action_0;

		// Token: 0x04008B4D RID: 35661
		[CompilerGenerated]
		private static Action<AmplifyImpostorsArrayElement> action_1;

		// Token: 0x04008B4E RID: 35662
		[CompilerGenerated]
		private static Action<AmplifyImpostorsArrayElement, bool> action_2;

		// Token: 0x04008B4F RID: 35663
		private TreeWind treeWind_0;

		// Token: 0x04008B50 RID: 35664
		public uint TypeId;
	}
}
