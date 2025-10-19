using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using PlayerIcons;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Arena.UI
{
	// Token: 0x02000F20 RID: 3872
	public class FaceCardView : MonoBehaviour
	{
		// Token: 0x14000197 RID: 407
		// (add) Token: 0x06007855 RID: 30805 RVA: 0x004610D8 File Offset: 0x0045F2D8
		// (remove) Token: 0x06007856 RID: 30806 RVA: 0x00461110 File Offset: 0x0045F310
		public event Action<int> Event_0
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

		// Token: 0x06007857 RID: 30807 RVA: 0x00461148 File Offset: 0x0045F348
		public void Init(string faceName, InventoryEquipment inventoryEquipment, GClass2197 customization, ToggleGroup toggleGroup, int callbackValue, Action<int> callback, bool isSelected)
		{
			this._label.text = faceName;
			this._playerIconImage.SetPresetIcon(customization, inventoryEquipment);
			this._toggle.group = toggleGroup;
			this.int_0 = callbackValue;
			this.method_3(callback);
			this._toggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.method_0));
			this._toggle.isOn = isSelected;
			this._toggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_0));
			this.method_2(isSelected ? EToggleState.Selected : EToggleState.Deselected);
			this.bool_0 = isSelected;
		}

		// Token: 0x06007858 RID: 30808 RVA: 0x001C8B10 File Offset: 0x001C6D10
		public void method_0(bool isSelected)
		{
			this.bool_0 = isSelected;
			if (isSelected)
			{
				Action<int> action = this.action_0;
				if (action != null)
				{
					action(this.int_0);
				}
			}
			this.method_2(isSelected ? EToggleState.Selected : EToggleState.Deselected);
		}

		// Token: 0x06007859 RID: 30809 RVA: 0x001C8B40 File Offset: 0x001C6D40
		public void method_1(bool isEnter)
		{
			if (!this.bool_0)
			{
				if (isEnter)
				{
					this.method_2(EToggleState.Hovered);
					return;
				}
				this.method_2(this.bool_0 ? EToggleState.Selected : EToggleState.Deselected);
			}
		}

		// Token: 0x0600785A RID: 30810 RVA: 0x004611E8 File Offset: 0x0045F3E8
		public void method_2(EToggleState toggleState)
		{
			foreach (FaceCardColorNode faceCardColorNode in this._stateColors)
			{
				if (faceCardColorNode.State == toggleState)
				{
					Image[] array = this._glows;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].color = faceCardColorNode.GlowColor;
					}
					array = this._shadows;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].color = faceCardColorNode.ShadowColor;
					}
				}
			}
		}

		// Token: 0x0600785B RID: 30811 RVA: 0x001C8B67 File Offset: 0x001C6D67
		public void method_3(Action<int> listener)
		{
			this.action_0 = null;
			this.Event_0 += listener;
		}

		// Token: 0x040065E0 RID: 26080
		[SerializeField]
		private TMP_Text _label;

		// Token: 0x040065E1 RID: 26081
		[SerializeField]
		private Toggle _toggle;

		// Token: 0x040065E2 RID: 26082
		[SerializeField]
		private ArenaToggleStateToImageColor _arenaToggleStateToImageColorDictionary = new ArenaToggleStateToImageColor();

		// Token: 0x040065E3 RID: 26083
		[SerializeField]
		private List<FaceCardColorNode> _stateColors = new List<FaceCardColorNode>();

		// Token: 0x040065E4 RID: 26084
		[SerializeField]
		private Image[] _glows;

		// Token: 0x040065E5 RID: 26085
		[SerializeField]
		private Image[] _shadows;

		// Token: 0x040065E6 RID: 26086
		[SerializeField]
		private PlayerIconImage _playerIconImage;

		// Token: 0x040065E7 RID: 26087
		[CompilerGenerated]
		private Action<int> action_0;

		// Token: 0x040065E8 RID: 26088
		private int int_0;

		// Token: 0x040065E9 RID: 26089
		private bool bool_0;
	}
}
