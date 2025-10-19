using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D75 RID: 7541
	public class HealingLimbSelector : UIInputNode
	{
		// Token: 0x170027CF RID: 10191
		// (get) Token: 0x0600E6CD RID: 59085 RVA: 0x00211A4A File Offset: 0x0020FC4A
		public bool IsActive
		{
			get
			{
				return this.taskCompletionSource_0 != null;
			}
		}

		// Token: 0x0600E6CE RID: 59086 RVA: 0x005ADEB0 File Offset: 0x005AC0B0
		public Task<EBodyPart?> Show(Item item, IHealthController healthController, List<EBodyPart> bodyParts, Vector2 sourcePosition, GClass2198 damageHistory = null)
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			this.list_1.Clear();
			base.transform.position = sourcePosition + this._quickUseButtonOffset;
			if (bodyParts.Count > 1 && item is MedKitItemClass)
			{
				bodyParts.Add(EBodyPart.Common);
			}
			this.int_1 = bodyParts.Count + 1;
			foreach (HealingLimbSelector.LimpViewKVP limpViewKVP in this._views)
			{
				EBodyPart key = limpViewKVP.Key;
				HealingLimbView view = limpViewKVP.View;
				view.BodyPartView.SetEffectsFilter(HealingLimbSelector.type_0);
				if (bodyParts.Contains(key))
				{
					this.list_1.Add(new ValueTuple<EBodyPart, HealingLimbView>(key, view));
					view.BodyPartView.Show(healthController, key, this.simpleTooltip_0, damageHistory);
					view.ShowGameObject();
				}
				else
				{
					view.HideGameObject();
				}
			}
			this._cancelView.gameObject.SetActive(true);
			this._cancelView.transform.SetAsLastSibling();
			this.method_3(0);
			this.ShowGameObject(false);
			this.method_0(null);
			this.taskCompletionSource_0 = new TaskCompletionSource<EBodyPart?>();
			return this.taskCompletionSource_0.Task;
		}

		// Token: 0x0600E6CF RID: 59087 RVA: 0x005ADFE8 File Offset: 0x005AC1E8
		public static bool TryGetLimbsToHealByItem(Item item, IHealthController healthController, out List<EBodyPart> result)
		{
			result = null;
			MedsItemClass medsItemClass = item as MedsItemClass;
			if (medsItemClass != null && healthController.IsItemForHealing(medsItemClass) && !(medsItemClass is DrugsItemClass) && !(medsItemClass is StimulatorItemClass))
			{
				List<EBodyPart> list = Enum.GetValues(typeof(EBodyPart)).Cast<EBodyPart>().ToList<EBodyPart>();
				list.Remove(EBodyPart.Common);
				result = new List<EBodyPart>();
				foreach (EBodyPart ebodyPart in list)
				{
					if (healthController.CanApplyItem(medsItemClass, ebodyPart))
					{
						result.Add(ebodyPart);
					}
					else if (medsItemClass is MedKitItemClass)
					{
						if (!healthController.GetBodyPartHealth(ebodyPart, false).AtMaximum)
						{
							result.Add(ebodyPart);
						}
						else
						{
							IEffect[] array = healthController.GetAllActiveEffects(ebodyPart).ToArray<IEffect>();
							for (int i = 0; i < array.Length; i++)
							{
								if (HealingLimbSelector.smethod_0(array[i].Type))
								{
									result.Add(ebodyPart);
									break;
								}
							}
						}
					}
				}
				return result.Count > 0;
			}
			return false;
		}

		// Token: 0x0600E6D0 RID: 59088 RVA: 0x005AE10C File Offset: 0x005AC30C
		[CanBeNull]
		public EBodyPart? GetSelectedLimb()
		{
			if (this.int_0 < this.list_1.Count)
			{
				return new EBodyPart?(this.list_1[this.int_0].Item1);
			}
			return null;
		}

		// Token: 0x0600E6D1 RID: 59089 RVA: 0x005AE154 File Offset: 0x005AC354
		public override void Close()
		{
			base.Close();
			this._cancelView.gameObject.SetActive(false);
			foreach (ValueTuple<EBodyPart, HealingLimbView> valueTuple in this.list_1)
			{
				valueTuple.Item2.HideGameObject();
			}
			this.method_5(this.int_0, false);
			this.list_1.Clear();
			this.method_0(null);
		}

		// Token: 0x0600E6D2 RID: 59090 RVA: 0x005AE1E8 File Offset: 0x005AC3E8
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!this.IsActive)
			{
				return InputNode.ETranslateResult.Ignore;
			}
			bool flag;
			if (GClass3744.TryGetSelectDirection(command, out flag))
			{
				if (flag)
				{
					this.method_1();
				}
				else
				{
					this.method_2();
				}
				return InputNode.ETranslateResult.Block;
			}
			EBoundItem eboundItem;
			if (GClass3744.SlotByConfirmCommandDictionary.TryGetValue(command, out eboundItem))
			{
				this.method_0(this.GetSelectedLimb());
				this.Close();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600E6D3 RID: 59091 RVA: 0x00211A55 File Offset: 0x0020FC55
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600E6D4 RID: 59092 RVA: 0x00211A57 File Offset: 0x0020FC57
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600E6D5 RID: 59093 RVA: 0x00211A5A File Offset: 0x0020FC5A
		public void method_0(EBodyPart? result)
		{
			TaskCompletionSource<EBodyPart?> taskCompletionSource = this.taskCompletionSource_0;
			if (taskCompletionSource != null)
			{
				taskCompletionSource.SetResult(result);
			}
			this.taskCompletionSource_0 = null;
		}

		// Token: 0x0600E6D6 RID: 59094 RVA: 0x00211A75 File Offset: 0x0020FC75
		public void method_1()
		{
			this.method_3((this.int_0 - 1 + this.int_1) % this.int_1);
		}

		// Token: 0x0600E6D7 RID: 59095 RVA: 0x00211A93 File Offset: 0x0020FC93
		public void method_2()
		{
			this.method_3((this.int_0 + 1) % this.int_1);
		}

		// Token: 0x0600E6D8 RID: 59096 RVA: 0x00211AAA File Offset: 0x0020FCAA
		public void method_3(int value)
		{
			this.method_5(this.int_0, false);
			this.method_5(value, true);
			this.int_0 = value;
		}

		// Token: 0x0600E6D9 RID: 59097 RVA: 0x00211AC8 File Offset: 0x0020FCC8
		public Color method_4(bool selected)
		{
			if (!selected)
			{
				return this._normalElementColor;
			}
			return this._selectedElementColor;
		}

		// Token: 0x0600E6DA RID: 59098 RVA: 0x005AE240 File Offset: 0x005AC440
		public void method_5(int index, bool isSelected)
		{
			Color color = this.method_4(isSelected);
			if (index < this.list_1.Count)
			{
				this.list_1[index].Item2.SetBackgroundColor(color);
				return;
			}
			if (index == this.list_1.Count)
			{
				this._cancelBackground.color = color;
			}
		}

		// Token: 0x0600E6DD RID: 59101 RVA: 0x005AE344 File Offset: 0x005AC544
		[CompilerGenerated]
		public static bool smethod_0(Type effectType)
		{
			Type[] array = HealingLimbSelector.type_0;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].IsAssignableFrom(effectType))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400AEBD RID: 44733
		private static readonly Type[] type_0 = new Type[]
		{
			typeof(GInterface341),
			typeof(GInterface361),
			typeof(GInterface362),
			typeof(GInterface357),
			typeof(GInterface346),
			typeof(GInterface358),
			typeof(GInterface362),
			typeof(GInterface343),
			typeof(GInterface342),
			typeof(GInterface344),
			typeof(GInterface347)
		};

		// Token: 0x0400AEBE RID: 44734
		[SerializeField]
		private HealingLimbSelector.LimpViewKVP[] _views;

		// Token: 0x0400AEBF RID: 44735
		[SerializeField]
		private GameObject _cancelView;

		// Token: 0x0400AEC0 RID: 44736
		[SerializeField]
		private Image _cancelBackground;

		// Token: 0x0400AEC1 RID: 44737
		[SerializeField]
		private Vector2 _quickUseButtonOffset;

		// Token: 0x0400AEC2 RID: 44738
		[SerializeField]
		private Color _normalElementColor;

		// Token: 0x0400AEC3 RID: 44739
		[SerializeField]
		private Color _selectedElementColor;

		// Token: 0x0400AEC4 RID: 44740
		private int int_0;

		// Token: 0x0400AEC5 RID: 44741
		private int int_1;

		// Token: 0x0400AEC6 RID: 44742
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400AEC7 RID: 44743
		private TaskCompletionSource<EBodyPart?> taskCompletionSource_0;

		// Token: 0x0400AEC8 RID: 44744
		[TupleElementNames(new string[]
		{
			"bodyPart",
			"view"
		})]
		private readonly List<ValueTuple<EBodyPart, HealingLimbView>> list_1 = new List<ValueTuple<EBodyPart, HealingLimbView>>();

		// Token: 0x020033C2 RID: 13250
		[Serializable]
		public struct LimpViewKVP
		{
			// Token: 0x040113FA RID: 70650
			public EBodyPart Key;

			// Token: 0x040113FB RID: 70651
			public HealingLimbView View;
		}
	}
}
