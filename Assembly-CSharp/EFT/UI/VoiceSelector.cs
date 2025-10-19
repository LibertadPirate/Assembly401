using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E8A RID: 7818
	[UsedImplicitly]
	public class VoiceSelector : UIElement
	{
		// Token: 0x0600F123 RID: 61731 RVA: 0x005D6708 File Offset: 0x005D4908
		public void Initialize(string currentVoice, EPlayerSide side, Func<MongoID, Task<bool>> onVoiceChanged)
		{
			this.func_0 = onVoiceChanged;
			this.gclass3681_0 = Singleton<CustomizationSolverClass>.Instance.GetAvailableVoices(side).OrderBy(new Func<GClass3681, string>(VoiceSelector.Class3007.class3007_0.method_0)).ToArray<GClass3681>();
			this.int_0 = 0;
			this.list_0.Clear();
			foreach (GClass3681 gclass in this.gclass3681_0)
			{
				this.list_0.Add(new ValueTuple<string, string>(gclass.Name, gclass.NameLocalizationKey));
				if (gclass.Prefab == currentVoice)
				{
					this.int_0 = this.list_0.Count - 1;
				}
			}
		}

		// Token: 0x0600F124 RID: 61732 RVA: 0x005D67C0 File Offset: 0x005D49C0
		public void Show(bool profileIsFree)
		{
			base.ShowGameObject();
			this.gclass3792_0 = new GClass3792();
			this._changeVoiceCanvas.SetUnlockStatus(profileIsFree, true);
			this.UI.AddDisposable<DropDownBox>(this._dropdown);
			this.UI.SubscribeEvent<int>(this._dropdown.OnValueChanged, new Action<int>(this.method_0));
			this._dropdown.Show(new Func<IEnumerable<string>>(this.method_4), null);
			this._dropdown.UpdateValue(this.int_0, false, null, null);
			this.method_1(true);
			this.UI.SubscribeEvent(this._button.OnClick, new UnityAction(this.method_5));
		}

		// Token: 0x0600F125 RID: 61733 RVA: 0x005D6884 File Offset: 0x005D4A84
		public void method_0(int currentIndex)
		{
			this.int_1 = currentIndex;
			this.method_1(this.int_1 == this.int_0);
			this.gclass3792_0.PlayVoice(this.list_0[this.int_1].Item1).HandleExceptions();
		}

		// Token: 0x0600F126 RID: 61734 RVA: 0x00219DFE File Offset: 0x00217FFE
		public void method_1(bool currentSelected)
		{
			this._button.Interactable = !currentSelected;
		}

		// Token: 0x0600F127 RID: 61735 RVA: 0x005D68D4 File Offset: 0x005D4AD4
		public Task method_2()
		{
			VoiceSelector.Struct1111 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.voiceSelector_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<VoiceSelector.Struct1111>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F128 RID: 61736 RVA: 0x00219E0F File Offset: 0x0021800F
		public void method_3(bool status)
		{
			this._button.gameObject.SetActive(!status);
			this._loader.SetActive(status);
		}

		// Token: 0x0600F129 RID: 61737 RVA: 0x00219E31 File Offset: 0x00218031
		public override void Close()
		{
			this.gclass3792_0 = null;
			base.Close();
		}

		// Token: 0x0600F12B RID: 61739 RVA: 0x00219E53 File Offset: 0x00218053
		[CompilerGenerated]
		public IEnumerable<string> method_4()
		{
			return this.list_0.Select(new Func<ValueTuple<string, string>, string>(VoiceSelector.Class3007.class3007_0.method_1)).ToArray<string>();
		}

		// Token: 0x0600F12C RID: 61740 RVA: 0x00219E84 File Offset: 0x00218084
		[CompilerGenerated]
		public void method_5()
		{
			this.method_2().HandleExceptions();
		}

		// Token: 0x0400B7E2 RID: 47074
		[SerializeField]
		private DropDownBox _dropdown;

		// Token: 0x0400B7E3 RID: 47075
		[SerializeField]
		private DefaultUIButton _button;

		// Token: 0x0400B7E4 RID: 47076
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B7E5 RID: 47077
		[SerializeField]
		private CanvasGroup _changeVoiceCanvas;

		// Token: 0x0400B7E6 RID: 47078
		[TupleElementNames(new string[]
		{
			"name",
			"localizationKey"
		})]
		private readonly List<ValueTuple<string, string>> list_0 = new List<ValueTuple<string, string>>();

		// Token: 0x0400B7E7 RID: 47079
		private int int_0;

		// Token: 0x0400B7E8 RID: 47080
		private int int_1;

		// Token: 0x0400B7E9 RID: 47081
		private GClass3792 gclass3792_0;

		// Token: 0x0400B7EA RID: 47082
		private Func<MongoID, Task<bool>> func_0;

		// Token: 0x0400B7EB RID: 47083
		private GClass3681[] gclass3681_0;

		// Token: 0x02003579 RID: 13689
		[CompilerGenerated]
		[Serializable]
		public class Class3007
		{
			// Token: 0x06014ED5 RID: 85717 RVA: 0x0025B329 File Offset: 0x00259529
			public string method_0(GClass3681 voice)
			{
				return voice.Name;
			}

			// Token: 0x06014ED6 RID: 85718 RVA: 0x0025B331 File Offset: 0x00259531
			public string method_1([TupleElementNames(new string[]
			{
				"name",
				"localizationKey"
			})] ValueTuple<string, string> x)
			{
				return x.Item2.Localized(null);
			}

			// Token: 0x04011A11 RID: 72209
			public static readonly VoiceSelector.Class3007 class3007_0 = new VoiceSelector.Class3007();

			// Token: 0x04011A12 RID: 72210
			public static Func<GClass3681, string> func_0;

			// Token: 0x04011A13 RID: 72211
			[TupleElementNames(new string[]
			{
				"name",
				"localizationKey"
			})]
			public static Func<ValueTuple<string, string>, string> func_1;
		}

		// Token: 0x0200357A RID: 13690
		[CompilerGenerated]
		public class Class3008
		{
			// Token: 0x06014ED8 RID: 85720 RVA: 0x0025B347 File Offset: 0x00259547
			public bool method_0(GClass3681 v)
			{
				return v.Name == this.voiceName;
			}

			// Token: 0x04011A14 RID: 72212
			public string voiceName;
		}
	}
}
