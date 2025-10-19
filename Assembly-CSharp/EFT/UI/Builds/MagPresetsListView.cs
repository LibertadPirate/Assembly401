using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI.Builds
{
	// Token: 0x020020C8 RID: 8392
	[UsedImplicitly]
	public class MagPresetsListView : UIElement
	{
		// Token: 0x17002B68 RID: 11112
		// (get) Token: 0x0601068B RID: 67211 RVA: 0x0022AA24 File Offset: 0x00228C24
		public GInterface152<MagazineBuildPresetClass> OnSelected
		{
			get
			{
				return this.gclass1626_0;
			}
		}

		// Token: 0x17002B69 RID: 11113
		// (get) Token: 0x0601068C RID: 67212 RVA: 0x0022AA2C File Offset: 0x00228C2C
		public GInterface152<MagazineBuildPresetClass> OnDelete
		{
			get
			{
				return this.gclass1626_1;
			}
		}

		// Token: 0x17002B6A RID: 11114
		// (get) Token: 0x0601068D RID: 67213 RVA: 0x0022AA34 File Offset: 0x00228C34
		public GInterface152<MagazineBuildPresetClass> OnRename
		{
			get
			{
				return this.gclass1626_2;
			}
		}

		// Token: 0x0601068E RID: 67214 RVA: 0x0062AA58 File Offset: 0x00628C58
		public void Show(MagazineBuildClass storage, MongoID? currentPresetId)
		{
			this.UI.Dispose();
			this.magazineBuildClass = storage;
			this.nullable_0 = currentPresetId;
			MagazineBuildClass magazineBuildClass = this.magazineBuildClass;
			magazineBuildClass.OnPresetAdded = (Action<MagazineBuildPresetClass>)Delegate.Combine(magazineBuildClass.OnPresetAdded, new Action<MagazineBuildPresetClass>(this.method_4));
			MagazineBuildClass magazineBuildClass2 = this.magazineBuildClass;
			magazineBuildClass2.OnPresetRemoved = (Action<MagazineBuildPresetClass>)Delegate.Combine(magazineBuildClass2.OnPresetRemoved, new Action<MagazineBuildPresetClass>(this.method_5));
			this.UI.AddDisposable(new Action(this.method_8));
			this.UI.SubscribeEvent<string>(this._searchField.OnValidatedTextChanged, new Action<string>(this.method_0));
			foreach (MagazineBuildPresetClass preset in this.magazineBuildClass.Presets)
			{
				this.method_4(preset);
			}
			this.method_6();
			this._presetMaxCountField.text = string.Format(" PRS\r\n/{0}", 30);
			base.ShowGameObject();
		}

		// Token: 0x0601068F RID: 67215 RVA: 0x0062AB74 File Offset: 0x00628D74
		public void SetPresetAsSelected(MagazineBuildPresetClass preset)
		{
			MongoID? mongoID = this.nullable_0;
			if (mongoID == ((preset != null) ? new MongoID?(preset.Id) : null))
			{
				return;
			}
			this.nullable_0 = ((preset != null) ? new MongoID?(preset.Id) : null);
			foreach (MagPresetsListView.Class2831 @class in this.list_0)
			{
				@class.SetSelectSilently(@class.Build.Id == this.nullable_0);
			}
		}

		// Token: 0x06010690 RID: 67216 RVA: 0x0062AC68 File Offset: 0x00628E68
		public void method_0(string text)
		{
			foreach (MagPresetsListView.Class2831 @class in this.list_0)
			{
				if (@class.Build.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 | MagazineBuildClass.GetCaliberName(@class.Build.Caliber).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					@class.View.ShowGameObject();
				}
				else
				{
					@class.View.HideGameObject();
				}
			}
		}

		// Token: 0x06010691 RID: 67217 RVA: 0x0062AD08 File Offset: 0x00628F08
		public void method_1(MagPresetsListView.Class2831 presetWrapper)
		{
			foreach (MagPresetsListView.Class2831 @class in this.list_0)
			{
				@class.SetSelectSilently(@class.Build.Id == this.nullable_0);
			}
			this.gclass1626_0.Invoke(presetWrapper.Build);
		}

		// Token: 0x06010692 RID: 67218 RVA: 0x0022AA3C File Offset: 0x00228C3C
		public void method_2(MagPresetsListView.Class2831 presetWrapper)
		{
			this.gclass1626_1.Invoke(presetWrapper.Build);
		}

		// Token: 0x06010693 RID: 67219 RVA: 0x0022AA4F File Offset: 0x00228C4F
		public void method_3(MagPresetsListView.Class2831 presetWrapper)
		{
			this.gclass1626_2.Invoke(presetWrapper.Build);
		}

		// Token: 0x06010694 RID: 67220 RVA: 0x0062AD98 File Offset: 0x00628F98
		public void method_4(MagazineBuildPresetClass preset)
		{
			MagPresetsListView.Class3500 @class = new MagPresetsListView.Class3500();
			@class.magPresetsListView_0 = this;
			MagPresetsListView.Class2831 class2;
			if (this.method_7(preset, out class2))
			{
				return;
			}
			MagPresetView magPresetView = this.list_1.FirstOrDefault<MagPresetView>() ?? UnityEngine.Object.Instantiate<MagPresetView>(this._presetViewTemplate, this._container, false);
			this.list_1.Remove(magPresetView);
			@class.wrapper = new MagPresetsListView.Class2831(this.magazineBuildClass, preset, magPresetView);
			@class.wrapper.Disposable.SubscribeEvent<bool>(@class.wrapper.OnSelect, new Action<bool>(@class.method_2));
			@class.wrapper.Disposable.SubscribeEvent(@class.wrapper.OnRemove, new Action(@class.method_0));
			@class.wrapper.Disposable.SubscribeEvent(@class.wrapper.OnEdit, new Action(@class.method_1));
			this.list_0.Add(@class.wrapper);
			if (preset.Id == this.nullable_0)
			{
				this.method_1(@class.wrapper);
			}
			this.method_6();
		}

		// Token: 0x06010695 RID: 67221 RVA: 0x0062AEC4 File Offset: 0x006290C4
		public void method_5(MagazineBuildPresetClass preset)
		{
			MagPresetsListView.Class2831 @class;
			if (!this.method_7(preset, out @class))
			{
				return;
			}
			this.list_0.Remove(@class);
			@class.Dispose(this.list_1);
			this.method_6();
		}

		// Token: 0x06010696 RID: 67222 RVA: 0x0062AEFC File Offset: 0x006290FC
		public void method_6()
		{
			this._presetCountField.text = this.magazineBuildClass.Presets.Count<MagazineBuildPresetClass>().ToString();
		}

		// Token: 0x06010697 RID: 67223 RVA: 0x0062AF2C File Offset: 0x0062912C
		public bool method_7(MagazineBuildPresetClass preset, out MagPresetsListView.Class2831 wrapper)
		{
			MagPresetsListView.Class3501 @class = new MagPresetsListView.Class3501();
			@class.preset = preset;
			wrapper = this.list_0.FirstOrDefault(new Func<MagPresetsListView.Class2831, bool>(@class.method_0));
			return wrapper != null;
		}

		// Token: 0x06010698 RID: 67224 RVA: 0x0062AF64 File Offset: 0x00629164
		public override void Close()
		{
			foreach (MagPresetsListView.Class2831 @class in this.list_0)
			{
				@class.Dispose(this.list_1);
			}
			this.list_0.Clear();
			base.Close();
		}

		// Token: 0x0601069A RID: 67226 RVA: 0x0062AFCC File Offset: 0x006291CC
		[CompilerGenerated]
		public void method_8()
		{
			MagazineBuildClass magazineBuildClass = this.magazineBuildClass;
			magazineBuildClass.OnPresetAdded = (Action<MagazineBuildPresetClass>)Delegate.Remove(magazineBuildClass.OnPresetAdded, new Action<MagazineBuildPresetClass>(this.method_4));
			MagazineBuildClass magazineBuildClass2 = this.magazineBuildClass;
			magazineBuildClass2.OnPresetRemoved = (Action<MagazineBuildPresetClass>)Delegate.Remove(magazineBuildClass2.OnPresetRemoved, new Action<MagazineBuildPresetClass>(this.method_5));
		}

		// Token: 0x0400CA37 RID: 51767
		[SerializeField]
		private ValidationInputField _searchField;

		// Token: 0x0400CA38 RID: 51768
		[SerializeField]
		private MagPresetView _presetViewTemplate;

		// Token: 0x0400CA39 RID: 51769
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400CA3A RID: 51770
		[SerializeField]
		private TMP_Text _presetCountField;

		// Token: 0x0400CA3B RID: 51771
		[SerializeField]
		private TMP_Text _presetMaxCountField;

		// Token: 0x0400CA3C RID: 51772
		private readonly OnEventClass<MagazineBuildPresetClass> gclass1626_0 = new OnEventClass<MagazineBuildPresetClass>();

		// Token: 0x0400CA3D RID: 51773
		private readonly OnEventClass<MagazineBuildPresetClass> gclass1626_1 = new OnEventClass<MagazineBuildPresetClass>();

		// Token: 0x0400CA3E RID: 51774
		private readonly OnEventClass<MagazineBuildPresetClass> gclass1626_2 = new OnEventClass<MagazineBuildPresetClass>();

		// Token: 0x0400CA3F RID: 51775
		private MagazineBuildClass magazineBuildClass;

		// Token: 0x0400CA40 RID: 51776
		private List<MagPresetsListView.Class2831> list_0 = new List<MagPresetsListView.Class2831>();

		// Token: 0x0400CA41 RID: 51777
		private List<MagPresetView> list_1 = new List<MagPresetView>();

		// Token: 0x0400CA42 RID: 51778
		private MongoID? nullable_0;

		// Token: 0x0200383F RID: 14399
		public class Class2831 : GClass3749<MagazineBuildPresetClass>
		{
			// Token: 0x17003503 RID: 13571
			// (get) Token: 0x0601574F RID: 87887 RVA: 0x00261801 File Offset: 0x0025FA01
			// (set) Token: 0x06015750 RID: 87888 RVA: 0x00261809 File Offset: 0x0025FA09
			public MagPresetView View { get; set; }

			// Token: 0x06015751 RID: 87889 RVA: 0x007172F8 File Offset: 0x007154F8
			public Class2831(MagazineBuildClass storage, MagazineBuildPresetClass preset, MagPresetView view) : base(preset)
			{
				this.View = view;
				int siblingIndex = storage.Presets.IndexOf(preset);
				view.transform.SetSiblingIndex(siblingIndex);
				view.Show(this);
			}

			// Token: 0x06015752 RID: 87890 RVA: 0x00261812 File Offset: 0x0025FA12
			public void Dispose(ICollection<MagPresetView> viewPool)
			{
				viewPool.Add(this.View);
				this.View.Close();
				this.View.transform.SetAsLastSibling();
				this.View = null;
				this.Disposable.Dispose();
			}

			// Token: 0x04012358 RID: 74584
			public readonly CompositeDisposableClass Disposable = new CompositeDisposableClass();

			// Token: 0x04012359 RID: 74585
			[CompilerGenerated]
			[NonSerialized]
			public MagPresetView MagPresetView_0;
		}

		// Token: 0x02003840 RID: 14400
		[CompilerGenerated]
		public class Class3500
		{
			// Token: 0x06015754 RID: 87892 RVA: 0x00261855 File Offset: 0x0025FA55
			public void method_0()
			{
				this.magPresetsListView_0.method_2(this.wrapper);
			}

			// Token: 0x06015755 RID: 87893 RVA: 0x00261868 File Offset: 0x0025FA68
			public void method_1()
			{
				this.magPresetsListView_0.method_3(this.wrapper);
			}

			// Token: 0x06015756 RID: 87894 RVA: 0x0026187B File Offset: 0x0025FA7B
			public void method_2(bool selected)
			{
				if (selected)
				{
					this.magPresetsListView_0.method_1(this.wrapper);
				}
			}

			// Token: 0x0401235A RID: 74586
			public MagPresetsListView magPresetsListView_0;

			// Token: 0x0401235B RID: 74587
			public MagPresetsListView.Class2831 wrapper;
		}

		// Token: 0x02003841 RID: 14401
		[CompilerGenerated]
		public class Class3501
		{
			// Token: 0x06015758 RID: 87896 RVA: 0x00261899 File Offset: 0x0025FA99
			public bool method_0(MagPresetsListView.Class2831 existingWrapper)
			{
				return existingWrapper.Build == this.preset;
			}

			// Token: 0x0401235C RID: 74588
			public MagazineBuildPresetClass preset;
		}
	}
}
