using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001431 RID: 5169
	public class AreaDetails : UIElement
	{
		// Token: 0x170018C1 RID: 6337
		// (get) Token: 0x0600A601 RID: 42497 RVA: 0x004F3DA4 File Offset: 0x004F1FA4
		public bool Boolean_0
		{
			get
			{
				if (!this.gclass2448_0.IsActive)
				{
					return false;
				}
				if (this.gclass2448_0.Type == EDetailsType.Fuel && this.bool_0)
				{
					return true;
				}
				if (this.gclass2448_0.Type != EDetailsType.NoFuel)
				{
					if (this.gclass2448_0.Type != EDetailsType.SwitchedOff)
					{
						return false;
					}
				}
				return this.bool_1;
			}
		}

		// Token: 0x0600A602 RID: 42498 RVA: 0x004F3E00 File Offset: 0x004F2000
		public void Show(AreaData data)
		{
			this.areaData_0 = data;
			GClass2447 areaBehaviour = this.areaData_0.Template.AreaBehaviour;
			this.gclass2448_0 = GeneratorBehaviour.FuelDetails;
			this.gclass2449_0 = areaBehaviour.DetailsGroup;
			this.method_0();
			this.method_1();
		}

		// Token: 0x0600A603 RID: 42499 RVA: 0x004F3E48 File Offset: 0x004F2048
		public void method_0()
		{
			if (this.gclass2448_0 == null)
			{
				return;
			}
			this.bool_0 = false;
			this.bool_1 = false;
			if (this.areaData_0.DisplayOutOfFuelIcon)
			{
				if (this.areaData_0.CurrentLevel == 0)
				{
					this.action_0 = this.areaData_0.LevelUpdated.Bind(new Action<bool>(this.method_10), false);
					return;
				}
				this.method_4();
			}
			bool boolean_ = this.Boolean_0;
			this.method_8(this._importantDetailsPanel, boolean_);
			if (boolean_)
			{
				this.method_9(this._importantDetailsPanel, this.gclass2448_0, default(GStruct297), true);
			}
			this.gclass2448_0.OnChanged += this.method_2;
		}

		// Token: 0x0600A604 RID: 42500 RVA: 0x004F3EFC File Offset: 0x004F20FC
		public void method_1()
		{
			if (this.gclass2449_0 != null && this.gclass2449_0.Count > 0)
			{
				foreach (GClass2448 detailsData in this.gclass2449_0)
				{
					this.method_5(detailsData);
				}
				this.gclass2449_0.OnDetailsChanged += this.method_7;
				return;
			}
		}

		// Token: 0x0600A605 RID: 42501 RVA: 0x004F3F78 File Offset: 0x004F2178
		public void method_2(GClass2448 datails, GStruct297 oldData)
		{
			bool boolean_ = this.Boolean_0;
			bool force;
			if (force = (this._importantDetailsPanel.gameObject.activeSelf ^ boolean_))
			{
				this.method_8(this._importantDetailsPanel, boolean_);
			}
			if (boolean_)
			{
				this.method_9(this._importantDetailsPanel, this.gclass2448_0, oldData, force);
			}
		}

		// Token: 0x0600A606 RID: 42502 RVA: 0x004F3FC8 File Offset: 0x004F21C8
		public void method_3()
		{
			if (this.areaData_0.CurrentLevel <= 0)
			{
				return;
			}
			this.method_4();
			this.method_2(this.gclass2448_0, default(GStruct297));
			this.action_0();
		}

		// Token: 0x0600A607 RID: 42503 RVA: 0x001E628F File Offset: 0x001E448F
		public void method_4()
		{
			EnergyControllerClass instance = Singleton<EnergyControllerClass>.Instance;
			this.bool_0 = (this.areaData_0.Template.Type == EAreaType.Generator);
			this.bool_1 = true;
		}

		// Token: 0x0600A608 RID: 42504 RVA: 0x004F400C File Offset: 0x004F220C
		public void method_5(GClass2448 detailsData)
		{
			DetailsPanel detailsPanel = UnityEngine.Object.Instantiate<DetailsPanel>(this._regularDetailsPanelTemplate, this._detailsContainer, false);
			this.dictionary_0.Add(detailsData, detailsPanel);
			this.method_6(detailsPanel, detailsData, default(GStruct297), true);
		}

		// Token: 0x0600A609 RID: 42505 RVA: 0x004F404C File Offset: 0x004F224C
		public void method_6(DetailsPanel view, GClass2448 datails, GStruct297 oldData, bool force)
		{
			if (view == null)
			{
				return;
			}
			bool force2;
			if (force2 = (force || (datails.IsActive ^ oldData.IsActive)))
			{
				this.method_8(view, datails.IsActive);
			}
			if (datails.IsActive)
			{
				this.method_9(view, datails, oldData, force2);
			}
		}

		// Token: 0x0600A60A RID: 42506 RVA: 0x004F409C File Offset: 0x004F229C
		public void method_7(GClass2449 group, GClass2448 detailsData, GStruct297 oldData, EDetailsChangeType changeType)
		{
			switch (changeType)
			{
			case EDetailsChangeType.Added:
				this.method_5(detailsData);
				return;
			case EDetailsChangeType.Removed:
			{
				DetailsPanel detailsPanel;
				if (!this.dictionary_0.TryGetValue(detailsData, out detailsPanel))
				{
					return;
				}
				if (detailsPanel != null)
				{
					UnityEngine.Object.Destroy(detailsPanel);
				}
				this.dictionary_0.Remove(detailsData);
				return;
			}
			case EDetailsChangeType.Changed:
			{
				DetailsPanel view;
				if (!this.dictionary_0.TryGetValue(detailsData, out view))
				{
					return;
				}
				this.method_6(view, detailsData, oldData, false);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x0600A60B RID: 42507 RVA: 0x001E62B7 File Offset: 0x001E44B7
		public void method_8(DetailsPanel view, bool value)
		{
			view.gameObject.SetActive(value);
		}

		// Token: 0x0600A60C RID: 42508 RVA: 0x004F4110 File Offset: 0x004F2310
		public void method_9(DetailsPanel detailsPanel, GClass2448 detailsData, GStruct297 oldData, bool force)
		{
			if (force || detailsData.Type != oldData.Type)
			{
				AreaDetails.DetailsDisplaySettings detailsDisplaySettings;
				if (this._detailsSettings.TryGetValue(detailsData.Type, out detailsDisplaySettings))
				{
					detailsPanel.SetIcon(detailsDisplaySettings.Icon);
					detailsPanel.SetBackgroundColor(detailsDisplaySettings.BackgroundColor);
				}
				force = true;
			}
			if (force || detailsData.Percentages != oldData.Percentages || detailsData.Time != oldData.Value)
			{
				detailsPanel.SetText(detailsData.Text);
			}
		}

		// Token: 0x0600A60D RID: 42509 RVA: 0x004F4190 File Offset: 0x004F2390
		public override void Close()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this._importantDetailsPanel.HideGameObject();
			if (this.gclass2448_0 != null)
			{
				this.gclass2448_0.OnChanged -= this.method_2;
			}
			foreach (KeyValuePair<GClass2448, DetailsPanel> keyValuePair in this.dictionary_0)
			{
				GClass2448 gclass;
				DetailsPanel detailsPanel;
				keyValuePair.Deconstruct(out gclass, out detailsPanel);
				DetailsPanel detailsPanel2 = detailsPanel;
				if (detailsPanel2 != null)
				{
					UnityEngine.Object.Destroy(detailsPanel2.gameObject);
				}
			}
			this.dictionary_0.Clear();
			if (this.gclass2449_0 != null)
			{
				this.gclass2449_0.OnDetailsChanged -= this.method_7;
				this.gclass2449_0 = null;
			}
		}

		// Token: 0x0600A60F RID: 42511 RVA: 0x001E62D8 File Offset: 0x001E44D8
		[CompilerGenerated]
		public void method_10(bool silent)
		{
			this.method_3();
		}

		// Token: 0x04008669 RID: 34409
		[SerializeField]
		private DetailsPanel _importantDetailsPanel;

		// Token: 0x0400866A RID: 34410
		[SerializeField]
		private DetailsPanel _regularDetailsPanelTemplate;

		// Token: 0x0400866B RID: 34411
		[SerializeField]
		private Transform _detailsContainer;

		// Token: 0x0400866C RID: 34412
		[SerializeField]
		private Dictionary<EDetailsType, AreaDetails.DetailsDisplaySettings> _detailsSettings;

		// Token: 0x0400866D RID: 34413
		private GClass2448 gclass2448_0;

		// Token: 0x0400866E RID: 34414
		private GClass2449 gclass2449_0;

		// Token: 0x0400866F RID: 34415
		private bool bool_0;

		// Token: 0x04008670 RID: 34416
		private bool bool_1;

		// Token: 0x04008671 RID: 34417
		private AreaData areaData_0;

		// Token: 0x04008672 RID: 34418
		private Action action_0;

		// Token: 0x04008673 RID: 34419
		private readonly Dictionary<GClass2448, DetailsPanel> dictionary_0 = new Dictionary<GClass2448, DetailsPanel>();

		// Token: 0x02002E06 RID: 11782
		[Serializable]
		public class DetailsDisplaySettings
		{
			// Token: 0x04010009 RID: 65545
			public Sprite Icon;

			// Token: 0x0401000A RID: 65546
			public Color BackgroundColor;
		}
	}
}
