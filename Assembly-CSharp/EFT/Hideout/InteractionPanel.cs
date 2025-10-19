using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.Hideout
{
	// Token: 0x0200142E RID: 5166
	public class InteractionPanel : AbstractPanel<List<ActionsTypesClass>>
	{
		// Token: 0x0600A5E6 RID: 42470 RVA: 0x004F33F0 File Offset: 0x004F15F0
		public override Task ShowContents()
		{
			ActionsReturnClass data = base.Stage.Interactions.Data;
			this.gclass3822_0 = new GClass3822<ActionsTypesClass, DefaultUIButton>(data.Actions, new Func<ActionsTypesClass, DefaultUIButton>(this.method_3), new Func<ActionsTypesClass, Transform>(this.method_4), new Action<ActionsTypesClass, DefaultUIButton>(this.method_2));
			this.UI.AddDisposable<GClass3822<ActionsTypesClass, DefaultUIButton>>(this.gclass3822_0);
			List<GClass2431> areaProducers = Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(base.AreaData);
			if (!areaProducers.IsNullOrEmpty<GClass2431>())
			{
				using (List<GClass2431>.Enumerator enumerator = areaProducers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						InteractionPanel.Class1990 @class = new InteractionPanel.Class1990();
						@class.interactionPanel_0 = this;
						@class.producer = enumerator.Current;
						if (@class.producer != null)
						{
							@class.producer.OnProductionComplete += this.method_1;
						}
						this.UI.AddDisposable(new Action(@class.method_0));
					}
				}
			}
			return Task.CompletedTask;
		}

		// Token: 0x0600A5E7 RID: 42471 RVA: 0x001E61D4 File Offset: 0x001E43D4
		public void method_1(GClass2431 _, Item[] items, GClass2438 producingItem)
		{
			this.SetInfo();
		}

		// Token: 0x0600A5E8 RID: 42472 RVA: 0x004F34FC File Offset: 0x004F16FC
		public void method_2(ActionsTypesClass action, DefaultUIButton button)
		{
			InteractionPanel.Class1991 @class = new InteractionPanel.Class1991();
			@class.action = action;
			this.UI.SubscribeEvent(button.OnClick, new UnityAction(@class.method_0));
			button.SetHeaderText(@class.action.Name);
			button.gameObject.SetActive(true);
			if (base.AreaData.Template.Type == EAreaType.CircleOfCultists)
			{
				ProductionBuildAbstractClass productionBuildAbstractClass = base.AreaData.CurrentStage.Production.Data[0];
				GClass2431 gclass = Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(base.AreaData)[0];
				GClass2438 gclass2;
				button.Interactable = (!gclass.ProducingItems.TryGetValue(productionBuildAbstractClass._id, out gclass2) || gclass2.AvailableForFinish);
			}
		}

		// Token: 0x0600A5E9 RID: 42473 RVA: 0x004F35BC File Offset: 0x004F17BC
		public override void SetInfo()
		{
			foreach (GameObject gameObject in this._additionalInfo.Values)
			{
				gameObject.SetActive(false);
			}
			EAreaType type = base.AreaData.Template.Type;
			if (type == EAreaType.Stash)
			{
				this._additionalInfo[EAreaType.Stash].SetActive(true);
				return;
			}
			if (type != EAreaType.CircleOfCultists)
			{
				return;
			}
			ProductionBuildAbstractClass productionBuildAbstractClass = base.AreaData.CurrentStage.Production.Data[0];
			GClass2438 gclass;
			bool active = Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(base.AreaData)[0].ProducingItems.TryGetValue(productionBuildAbstractClass._id, out gclass) && gclass.Progress >= 1.0;
			this._additionalInfo[EAreaType.CircleOfCultists].SetActive(active);
		}

		// Token: 0x0600A5EB RID: 42475 RVA: 0x001E61E4 File Offset: 0x001E43E4
		[CompilerGenerated]
		public DefaultUIButton method_3(ActionsTypesClass template)
		{
			return this._interactionButtonTemplate;
		}

		// Token: 0x0600A5EC RID: 42476 RVA: 0x001E61EC File Offset: 0x001E43EC
		[CompilerGenerated]
		public Transform method_4(ActionsTypesClass container)
		{
			return this._interactionButtonsContainer;
		}

		// Token: 0x04008653 RID: 34387
		[SerializeField]
		private DefaultUIButton _interactionButtonTemplate;

		// Token: 0x04008654 RID: 34388
		[SerializeField]
		private RectTransform _interactionButtonsContainer;

		// Token: 0x04008655 RID: 34389
		[SerializeField]
		private Dictionary<EAreaType, GameObject> _additionalInfo;

		// Token: 0x04008656 RID: 34390
		private GClass3822<ActionsTypesClass, DefaultUIButton> gclass3822_0;

		// Token: 0x02002DF7 RID: 11767
		[CompilerGenerated]
		public class Class1990
		{
			// Token: 0x06013532 RID: 79154 RVA: 0x00249E53 File Offset: 0x00248053
			public void method_0()
			{
				if (this.producer != null)
				{
					this.producer.OnProductionComplete -= this.interactionPanel_0.method_1;
				}
			}

			// Token: 0x0400FFD0 RID: 65488
			public GClass2431 producer;

			// Token: 0x0400FFD1 RID: 65489
			public InteractionPanel interactionPanel_0;
		}

		// Token: 0x02002DF8 RID: 11768
		[CompilerGenerated]
		public class Class1991
		{
			// Token: 0x06013534 RID: 79156 RVA: 0x00249E81 File Offset: 0x00248081
			public void method_0()
			{
				this.action.Action();
			}

			// Token: 0x0400FFD2 RID: 65490
			public ActionsTypesClass action;
		}
	}
}
